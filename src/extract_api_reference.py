"""Extracts the doc comments of UnrealScript sources into api-reference.json.

Usage: python extract_api_reference.py <UE3 dir>/Development/Src

The result maps package -> class -> {comment, properties, functions, structs, enums}.
"""

import json
import re
import sys
from dataclasses import dataclass, field
from itertools import pairwise
from pathlib import Path

PACKAGES = ["Core", "Engine", "GFxUI", "IpDrv", "OnlineSubsystemPC", "WinDrv"]
OUTPUT = Path(__file__).with_name("api-reference.json")

# Their documented behaviour doesn't match what the function does in Arkham City
MISLEADING = {
    "Actor.DebugFreezeGame",
    "Actor.ForceNetRelevant",
    "Actor.OnToggleHidden",
    "Camera.UpdateCamera",
    "DownloadableContentManager.Init",
    "GameInfo.RecalculateSkillRating",
    "Pawn.MessagePlayer",
    "Pawn.SetDyingPhysics",
    "PlayerController.AddDebugText",
    "PlayerController.DrawDebugTextList",
    "PlayerController.ReloadProfileSettings",
}

TOKEN = re.compile(
    r"""/\*.*?\*/                               # block comment
    |//[^\n]*(?:\n[ \t]*//[^\n]*)*              # run of line comments
    |^[ \t]*[`#][^\n]*|`\{\w+\}              # preprocessor line or macro
    |"(?:\\.|[^"\\\n])*"|'[^'\n]*'
    |\n|[{};,]|[^\S\n]+|[^\s{};,/"']+|.""",
    re.S | re.M | re.X,
)
BOILERPLATE = re.compile(r"copyright|^epic =|^class declaration$|^end standby cheat vars$", re.I)
# Epic's own function docs start with a banner too
EPIC_DOC = re.compile(r"/\*+\s*epic =", re.I)
LICENSE = re.compile(r".*Licensees may use this file.*ANY PURPOSE\.?", re.S)
BANNER = re.compile(r"([-=*~/#])\1{7,}")
CODE = re.compile(
    r"^(?:var|const|native|simulated|final|static|function|event|delegate|struct|enum)\b.*[;({]$"
    r"|^[\w.\[\]]+\s*(?:=.*|\(.*\));$"
)
TAGS = {
    **dict.fromkeys(["param", "params", "paramn", "parameter", "arapm"], "param"),
    **dict.fromkeys(["return", "returns", "erturn"], "return"),
    **dict.fromkeys(["todo", "fixme", "debug", "name"], "drop"),
}


def comment_lines(raw):
    if raw.startswith("/*"):
        raw = LICENSE.sub("", re.sub(r"^/\*+|\*+/$", "", raw))
        lines = [re.sub(r"^\s*/?\*+", "", line) for line in raw.split("\n")]
    else:
        lines = [re.sub(r"^\s*//+[!<*]*|\*+/\s*$", "", line) for line in raw.split("\n")]
    lines = [re.sub(r"\s+", " ", line).strip() for line in lines]
    lines = [
        line
        for line in lines
        if not BOILERPLATE.search(line)
        and not (BANNER.search(line) and not re.search(r"\w{2}", line))
    ]
    if all(CODE.search(line) for line in lines if line):
        return []
    # Some blocks consist of line comments; elsewhere the slashes belong to code examples
    if all(line.startswith("//") for line in lines if line):
        lines = [line.lstrip("/ ") for line in lines]
    return lines


def make_doc(raw, name, params=()):
    """Splits a comment into its description, parameter docs and return value doc."""
    title = rf"^::\w+(?:\(\))?$|^(?:class\s+|::)?{name}\s*(?:\.uc\b\s*[:-]?|[:.-]+(?=\s|$)|\(\)$|$)\s*"
    lines = comment_lines(raw)
    while lines and not (first := re.sub(title, "", lines[0], count=1, flags=re.I)):
        lines.pop(0)
    lines[:1] = [first] if lines else []

    known = {param.lower(): param for param in params}
    description, param_docs, returns = [], {}, []
    target = description
    for line in lines:
        if tag := re.match(r"@\s*(\w+)[:.]?\s*(?:[-:]\s+)?(.*)", line):
            word, line = tag.groups()
            kind = TAGS.get(word.lower())
            if word.lower() in known:
                kind, line = "param", f"{word} {line}"
            if kind == "param":
                target = []
                if match := re.match(r"\W*(?:(?:in|out|optional)\b\W*)*(\w+)[^\w(]*(.*)", line, re.I):
                    param, line = match.groups()
                    if param.lower() in known:
                        target = param_docs.setdefault(known[param.lower()], [])
            elif kind == "return":
                target = returns
            elif kind == "drop":
                target = []
            else:
                target, line = description, line and f"{word.capitalize()}: {line}"
        target.append(line)

    def text(lines):
        joined = re.sub(r"\n{3,}", "\n\n", "\n".join(lines)).strip()
        return joined if re.search(r"[A-Za-z]{2}", joined) else ""

    doc = {
        "comment": text(description),
        "params": {param: text(lines) for param, lines in param_docs.items() if text(lines)},
        "returns": text(returns),
    }
    return {key: value for key, value in doc.items() if value}


@dataclass
class Statement:
    above: str
    detached: bool
    indent: int
    header: str = ""
    trailing: str = ""
    body: list = field(default_factory=list)

    def doc(self, kind, name, params=()):
        above = self.above
        is_line = above.startswith("//")
        # Apart from class headers, these are headings for a group of members
        is_banner = BANNER.search(above) and not EPIC_DOC.match(above)
        if kind != "class" and (is_banner or is_line and self.detached):
            above = ""
        doc = make_doc(above, name, params)
        trailing = make_doc(self.trailing, name, params)
        if is_line:
            return trailing or doc
        if "comment" in doc and "comment" in trailing:
            doc["comment"] += "\n\n" + trailing["comment"]
        return {**trailing, **doc}


def split_statements(tokens, end=";"):
    """Splits tokens at `end` or after a body and finds the comments of each statement."""
    statements, current = [], None
    above, newlines = "", 0
    index = 0
    while index < len(tokens):
        match, token = tokens[index], tokens[index][0]
        index += 1

        if token.isspace() or token.lstrip()[0] in "`#":
            newlines += token == "\n"
            if current:
                current.header += " "
            continue

        if token.startswith(("//", "/*")):
            if statements and newlines == 0 and (not current or end == ","):
                # Deeper lines continue a trailing comment, others belong to the next statement
                lines, count = [token], 1
                if token.startswith("//"):
                    lines = token.split("\n")
                    while count < len(lines) and indent_of(lines[count]) > statements[-1].indent:
                        count += 1
                statements[-1].trailing = "\n".join(lines[:count])
                above = "\n".join(lines[count:])
            elif not current:
                # Line comments between a doc comment and its member are notes or disabled code
                is_note = token.startswith("//") and above.startswith("/*") and newlines == 1
                if not (is_note and any(comment_lines(above))):
                    above = token
            newlines = 0
            continue

        complete = token == end
        if not current and token not in (";", end):
            line_start = match.string.rfind("\n", 0, match.start()) + 1
            indent = indent_of(match.string[line_start : match.end()])
            current = Statement(above, newlines > 1, indent)
            statements.append(current)
            above = ""
        if token == "{":
            start, depth = index, 1
            while depth:
                if index == len(tokens):
                    raise ValueError(f"Unclosed block: {current.header}")
                depth += {"{": 1, "}": -1}.get(tokens[index][0], 0)
                index += 1
            # `var pointer Data{FType}` and `struct {DOUBLE} double` only name a C++ type
            if re.match(r"(?:var|const)\b|struct\s*$", current.header):
                if re.search(r"\b(?:enum|struct)\s+\w+\s*$", current.header):
                    current.body = tokens[start : index - 1]
                    current.header += "{} "
            else:
                current.body = tokens[start : index - 1]
                complete = True
        elif current and token != end:
            current.header += token
        if complete:
            current = None
        newlines = 0

    # A line comment above several variables is a heading for all of them
    for first, second in pairwise(statements):
        is_group = first.header.startswith("var") and second.header.startswith("var")
        if is_group and not (first.trailing or second.above or second.trailing or second.detached):
            first.detached = True
    return statements


def indent_of(line):
    return len(line) - len(line.lstrip(" "))


def parse_declarations(header):
    """Yields the kind, name and parameters of everything that a statement declares."""
    if match := re.match(r"(?:class|interface)\s+(\w+)", header, re.I):
        yield "class", match[1], []
    elif match := re.match(r"(?:var\b.*\b)?enum\s+(\w+)", header, re.S | re.I):
        yield "enums", match[1], []
    elif match := re.match(r"(?:var\b.*\b)?struct\b([^{]*)", header, re.S | re.I):
        specifiers = re.sub(r"\([^)]*\)|\bextends\b.*", "", match[1], flags=re.S | re.I)
        yield "structs", re.findall(r"\w+", specifiers)[-1], []
    elif match := re.search(
        r"\b(?:function|event|delegate)\b[^(]*?(\w+)\s*\((.*)\)", header, re.S | re.I
    ):
        parts = [re.sub(r"=.*|\[.*", "", part, flags=re.S) for part in match[2].split(",")]
        params = [name for part in parts for name in re.findall(r"\w+", part)[-1:]]
        yield "functions", match[1], params

    if re.match(r"var\b", header, re.I):
        previous = None
        while previous != header:
            previous = header
            header = re.sub(r"<[^<>]*>|\([^()]*\)|\[[^\[\]]*\]", " ", header)
        for part in header.split(","):
            yield "properties", re.findall(r"\w+", part)[-1], []


def parse(text):
    """Returns the documented members of a class, in the shape stored in the JSON."""
    text = text.replace("\r\n", "\n").expandtabs(4)
    result, class_name = {}, ""
    for statement in split_statements(list(TOKEN.finditer(text))):
        for kind, name, params in parse_declarations(statement.header):
            if kind == "class":
                class_name = name
                result.update(statement.doc(kind, name))
                continue
            if f"{class_name}.{name}" in MISLEADING:
                continue
            entry = result.setdefault(kind, {}).setdefault(name, {})
            entry.update(statement.doc(kind, name, params))
            if kind == "structs":
                if match := re.search(r"\bextends\s+(?:\w+\.)?(\w+)", statement.header, re.I):
                    entry["extends"] = match[1]
                for member in split_statements(statement.body):
                    for member_kind, member_name, _ in parse_declarations(member.header):
                        docs = entry.setdefault(member_kind, {})
                        docs[member_name] = member.doc(member_kind, member_name)
            elif kind == "enums":
                for value in split_statements(statement.body, ","):
                    value_name = re.match(r"\w+", value.header)[0]
                    entry.setdefault("values", {})[value_name] = value.doc("values", value_name)
    return prune(result)


def inherit_struct_docs(reference):
    """Copies member docs into child structs, because the bindings repeat the inherited members."""
    classes = [docs for package in reference.values() for docs in package.values()]
    structs = [(name, docs) for item in classes for name, docs in item.get("structs", {}).items()]
    by_name = {name.lower(): docs for name, docs in structs}

    def member_docs(struct):
        parent = by_name.get(struct.get("extends", "").lower(), {})
        return {**(member_docs(parent) if parent else {}), **struct.get("properties", {})}

    inherited = [member_docs(docs) for _, docs in structs]
    for (_, docs), members in zip(structs, inherited):
        docs.pop("extends", None)
        docs["properties"] = members


def prune(node):
    """Removes members without docs."""
    if not isinstance(node, dict):
        return node
    pruned = {key: prune(value) for key, value in node.items()}
    return {key: value for key, value in pruned.items() if value}


def read_source(path):
    data = path.read_bytes()
    is_utf16 = data[:2] in (b"\xff\xfe", b"\xfe\xff")
    return data.decode("utf-16" if is_utf16 else "cp1252", "replace")


def self_check():
    result = parse(
        """/** Copyright Epic */
//=========================
// Test: The <b>class</b>.
//=========================

class Test extends Object;

/************************
 * Heading
 ************************/
var int Plain;

// Group
var int GroupA;
var int GroupB;

//
// Resets it.
//
function Reset();

var(Cat) enum EMode // ignored
{
    M_One, // First
    /** Second */
    M_Two<DisplayName=Two>
} Mode;
var int Trailing; // Starts
                  // and ends
// Above
var array<int> List[4];
/** Some data */
// @fixme rename
struct native Data extends Base
{
    /** Member, both */
    var float A, B;
    structcpptext { /** Not a doc */ int C; }
};
/** Parent */
struct Base
{
    var int Old; // Inherited
};
/* `if (Commented) {
`log("out"); */
/**
 * Does it.
 * @param Foo, the foo
 *   on two lines
 * @param (out) Bar - the bar
 * @param Missing nothing
 * @todo later
 * @return the result
 */
`if(`notdefined(FINAL_RELEASE))
native(12) final `{no_calls} function bool Run(optional array<int> foo[2] = 3, int Bar);
`endif
state S { /** In a state */ function Hidden() {} }
/** After */
event Last() { /* body */ }
/* epic ==========
 * ::Banner
 *
 * Real docs.
 * ==========
 */
Function Banner(int Speed);
/** Draws. @see x
 * @param Speed (opt) - how fast */
function Both(int Speed); // SLOW!
/*
// Slashes
// in a block
*/
function Slashes();
/** Usage:
 * // Comment
 * Run(); */
function Example();
"""
    )
    inherit_struct_docs({"Package": {"Test": result}})
    assert result == {
        "comment": "The <b>class</b>.",
        "enums": {
            "EMode": {"values": {"M_One": {"comment": "First"}, "M_Two": {"comment": "Second"}}}
        },
        "properties": {
            "Trailing": {"comment": "Starts\nand ends"},
            "List": {"comment": "Above"},
        },
        "structs": {
            "Data": {
                "comment": "Some data",
                "properties": {
                    "Old": {"comment": "Inherited"},
                    "A": {"comment": "Member, both"},
                    "B": {"comment": "Member, both"},
                },
            },
            "Base": {"comment": "Parent", "properties": {"Old": {"comment": "Inherited"}}},
        },
        "functions": {
            "Reset": {"comment": "Resets it."},
            "Run": {
                "comment": "Does it.",
                "params": {"foo": "the foo\non two lines", "Bar": "the bar"},
                "returns": "the result",
            },
            "Last": {"comment": "After"},
            "Slashes": {"comment": "in a block"},
            "Example": {"comment": "Usage:\n// Comment\nRun();"},
            "Banner": {"comment": "Real docs."},
            "Both": {
                "comment": "Draws. @see x\n\nSLOW!",
                "params": {"Speed": "(opt) - how fast"},
            },
        },
    }, result


def main():
    if len(sys.argv) != 2:
        sys.exit(__doc__)
    self_check()

    reference = {}
    for package in PACKAGES:
        sources = sorted(Path(sys.argv[1], package, "Classes").glob("*.uc"))
        if not sources:
            sys.exit(f"No UnrealScript sources of {package} in {sys.argv[1]}")
        reference[package] = {path.stem: parse(read_source(path)) for path in sources}

    inherit_struct_docs(reference)
    text = json.dumps(prune(reference), indent=2, ensure_ascii=False)
    OUTPUT.write_text(text + "\n", encoding="utf-8", newline="\n")


if __name__ == "__main__":
    main()

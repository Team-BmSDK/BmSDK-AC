#include "pch.h"
#include "Printer.h"
#include "Framework/ClassInfo.h"

#include <regex>
#include <sstream>

int Printer::IndentLevel = 0;

/// Finds an entry of the API reference, or an empty one. UnrealScript names are case-insensitive.
static const json& FindDocs(const json& docs, const string& name)
{
    static const json empty = json::object();

    for (auto it = docs.begin(); it != docs.end(); ++it)
    {
        if (_stricmp(it.key().c_str(), name.c_str()) == 0)
        {
            return *it;
        }
    }

    return empty;
}

void Printer::PrintFile(const ClassInfo& _class, const json& docs, ostream& out)
{
    // Print namespace declaration
    Printer::Indent(out) << "namespace " << _class.PackageNameManaged << ";" << endl;
    out << endl;

    auto& classDocs = FindDocs(FindDocs(docs, _class.PackageName), _class.Name);

    // Print type
    if (_class.IsInterface)
    {
        // Print interface declaration
        Printer::PrintInterface(_class, classDocs, out);
    }
    else
    {
        // Print class declaration
        Printer::PrintClass(_class, classDocs, out);
    }
}

void Printer::PrintInterface(const ClassInfo& _class, const json& docs, ostream& out)
{
    // Print interface comment
    Printer::PrintSummary(docs, out);

    // Print interface declaration
    Printer::Indent(out) << "public partial interface " << _class.ManagedName;

    // Workaround to prevent Core.Interface from trying to inherit GameObject
    if (_class.PathName != "Core.Interface" && _class.Super)
    {
        out << " : " << _class.Super->PackageNameManaged << "." << _class.Super->ManagedName;
    }
    out << endl;

    // Print interface body
    Printer::Indent(out) << "{" << endl;
    Printer::PushIndent();
    {
        for (auto i = 0u; i < _class.Members.size(); i++)
        {
            auto member = _class.Members[i];
            if (!dynamic_cast<PropertyInfo*>(member))
            {
                Printer::PrintMember(member, docs, true, out);

                if (i < _class.Members.size() - 1)
                {
                    out << endl;
                }
            }
        }
    }
    Printer::PopIndent();
    Printer::Indent(out) << "}" << endl;
}

void Printer::PrintClass(const ClassInfo& _class, const json& docs, ostream& out)
{
    // Print class comment
    Printer::PrintSummary(docs, out);

    // Print class declaration
    Printer::Indent(out) << "public partial class " << _class.ManagedName << " : ";
    // Print base class
    if (_class.Super)
    {
        out << _class.Super->PackageNameManaged << "." << _class.Super->ManagedName << ", ";
    }
    // Print implemented interfaces
    if (!_class.Interfaces.empty())
    {
        for (auto& interfaceName : _class.Interfaces)
        {
            out << interfaceName << ", ";
        }
    }
    out << "BmSDK.IGameObject" << endl;

    // Print class body
    Printer::Indent(out) << "{" << endl;
    Printer::PushIndent();
    {
        // Print StaticClass() helper
        Printer::Indent(out) << "static BmSDK.Class s_staticClass = null;" << endl;
        Printer::Indent(out) << "public static BmSDK.Class StaticClass()" << endl;
        Printer::Indent(out) << "{" << endl;
        Printer::PushIndent();
        {
            Printer::Indent(out) << "if (s_staticClass is null)" << endl;
            Printer::Indent(out) << "{" << endl;
            Printer::PushIndent();
            {
                Printer::Indent(out)
                    << "s_staticClass = StaticFindObjectChecked<Class>(null, null, \""
                    << _class.PathName << "\", false);" << endl;
                Printer::Indent(out) << "s_staticClass.AddToRoot();" << endl;
            }
            Printer::PopIndent();
            Printer::Indent(out) << "}" << endl;

            Printer::Indent(out) << "return s_staticClass;" << endl;
        }
        Printer::PopIndent();
        Printer::Indent(out) << "}" << endl;

        out << endl;

        // Print strongly-typed CDO getter.
        if (_class.ManagedName != "Class")
        {
            Printer::Indent(out) << "/// <summary>" << endl;
            Printer::Indent(out) << "/// Gets the class default object as "
                << _class.ManagedName << "." << endl;
            Printer::Indent(out) << "/// </summary>" << endl;
            Printer::Indent(out) << "public static " << _class.ManagedName
                << " DefaultObject => (" << _class.ManagedName
                << ")StaticClass().DefaultObject;" << endl;

            out << endl;
        }

        // Print internal ctor
        Printer::Indent(out) << "internal " << _class.ManagedName << "() { }" << endl << endl;

        // Print main ctor (unless abstract)
        if (!_class.IsAbstract)
        {
            Printer::Indent(out) << "/// <summary>" << endl;
            Printer::Indent(out) << "/// Constructs a new " << _class.ManagedName << endl;
            Printer::Indent(out) << "/// </summary>" << endl;

            if (_class.IsActor)
            {
                Printer::Indent(out)
                    << "public " << _class.ManagedName
                    << "(System.Numerics.Vector3 Location = default, "
                    "BmSDK.Rotator Rotation = default, "
                    "BmSDK.Engine.Actor Template = null, "
                    "BmSDK.GameObject Owner = null, "
                    "BmSDK.GameObject Instigator = null, "
                    "BmSDK.Engine.Level Level = null) "
                    "{ BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => "
                    "BmSDK.Framework.Game.SpawnActorInternal(StaticClass(), "
                    "default, Location, Rotation, Template, Owner, Instigator, Level)); }"
                    << endl
                    << endl;
            }
            else
            {
                Printer::Indent(out)
                    << "public " << _class.ManagedName
                    << "(BmSDK.GameObject Outer, string Name = null, "
                    "BmSDK.GameObject.EObjectFlags SetFlags = 0, "
                    << _class.ManagedName
                    << " Template = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => "
                    "ConstructObjectInternal(StaticClass(), Outer, Name, SetFlags, Template)); }"
                    << endl
                    << endl;
            }
        }

        // Print pointer ctor
        Printer::Indent(out) << "/// <summary>" << endl;
        Printer::Indent(out)
            << "/// Constructs a new wrapper instance from the given object pointer." << endl;
        Printer::Indent(out) << "/// </summary>" << endl;
        Printer::Indent(out) << "protected " << _class.ManagedName << "(nint ptr)";
        if (_class.Name == "Object")
        {
            out << " { Ptr = ptr; }" << endl;
        }
        else
        {
            out << " : base(ptr) { }" << endl;
        }
        out << endl;

        // Print strongly-typed ScriptComponent helpers
        Printer::PrintScHelpers(_class, out);

        // Print fields
        for (auto i = 0u; i < _class.Members.size(); i++)
        {
            // Don't print any members for intrinsic classes - they occasionally exist
            // at runtime, but we just want their declaration so we can reference them.
            if (_class.IsIntrinsic)
            {
                break;
            }

            Printer::PrintMember(_class.Members[i], docs, false, out);

            if (i < _class.Members.size() - 1)
            {
                out << endl;
            }
        }
    }
    Printer::PopIndent();
    Printer::Indent(out) << "}" << endl;
}

void Printer::PrintScHelpers(const ClassInfo& _class, ostream& out)
{
    auto type = _class.ManagedName;
    Printer::PrintScHelper("void", "AttachScriptComponent", false, false, false, type, out);
    Printer::PrintScHelper("TComponent", "AttachScriptComponent", true, true, true, type, out);
    Printer::PrintScHelper("bool", "HasScriptComponent", false, false, false, type, out);
    Printer::PrintScHelper("bool", "HasScriptComponent", true, false, false, type, out);
    Printer::PrintScHelper("TComponent", "GetScriptComponent", true, false, true, type, out);

    // Print GetScriptComponents (list)
    Printer::Indent(out) << "/// <inheritdoc cref=\"GameObject.GetScriptComponents(Type)\"/>" << endl;
    Printer::Indent(out) << "public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()" << endl;
    Printer::PushIndent();
    Printer::Indent(out) << "where TComponent : class, Framework.IScriptComponent<" << type << ">" << endl;
    Printer::Indent(out) << "=> ((GameObject)this).GetScriptComponents(typeof(TComponent))"
        << ".Cast<TComponent>().ToList();" << endl;
    Printer::PopIndent();
    out << endl;

    Printer::PrintScHelper("void", "DetachScriptComponent", false, false, false, type, out);
    Printer::PrintScHelper("void", "DetachScriptComponents", true, false, false, type, out);
}

void Printer::PrintScHelper(string returnType, string helper, bool generic, bool ctor, bool cast, string type, ostream& out)
{
    if (generic)
    {
        Printer::Indent(out) << "/// <inheritdoc cref=\"GameObject." << helper << "(Type)\"/>" << endl;
        Printer::Indent(out) << "public " << returnType << " " << helper << "<TComponent>()" << endl;
        Printer::PushIndent();
        Printer::Indent(out) << "where TComponent : class, Framework.IScriptComponent<" << type << ">"
            << (ctor ? ", new()" : "") << endl;
        Printer::Indent(out) << "=> " << (cast ? "(TComponent)" : "")
            << "((GameObject)this)." << helper << "(typeof(TComponent));" << endl;
        Printer::PopIndent();
        out << endl;
    }
    else
    {
        Printer::Indent(out) << "/// <inheritdoc cref=\"GameObject." << helper << "(Framework.IScriptComponent)\"/>" << endl;
        Printer::Indent(out) << "public " << returnType << " " << helper << "<TComponent>(TComponent component)" << endl;
        Printer::PushIndent();
        Printer::Indent(out) << "where TComponent : class, Framework.IScriptComponent<" << type << ">" << endl;
        Printer::Indent(out) << "=> ((GameObject)this)." << helper << "((Framework.IScriptComponent)component);" << endl;
        Printer::PopIndent();
        out << endl;
    }

}

void Printer::PrintStruct(const StructInfo& _struct, const json& docs, ostream& out)
{
    // Print struct comment
    Printer::PrintSummary(docs, out);

    // Print struct declaration
    Printer::Indent(out) << "[StructLayout(LayoutKind.Explicit, Size = " << _struct.Stride
        << ")]" << endl;
    Printer::Indent(out) << "public partial record struct " << _struct.ManagedName << endl;

    // Print struct body
    Printer::Indent(out) << "{" << endl;
    Printer::PushIndent();
    {
        for (auto i = 0u; i < _struct.Members.size(); i++)
        {
            Printer::PrintMember(_struct.Members[i], docs, false, out);

            if (i < _struct.Members.size() - 1)
            {
                out << endl;
            }
        }
    }
    Printer::PopIndent();
    Printer::Indent(out) << "}" << endl;
}

void Printer::PrintEnum(const EnumInfo& _enum, const json& docs, ostream& out)
{
    // Print prop comment
    Printer::PrintSummary(docs, out);

    // Print prop declaration
    Printer::Indent(out) << "public enum " << _enum.ManagedName << " : byte" << endl;

    // Print prop body
    Printer::Indent(out) << "{" << endl;
    Printer::PushIndent();
    {
        auto& valueDocs = FindDocs(docs, "values");
        for (auto i = 0u; i < _enum.Names.size(); i++)
        {
            Printer::PrintSummary(FindDocs(valueDocs, _enum.Names.at(i)), out);
            Printer::Indent(out) << _enum.Names.at(i) << " = " << i << "," << endl;
        }
    }
    Printer::PopIndent();
    Printer::Indent(out) << "}" << endl;
}

void Printer::PrintProperty(const PropertyInfo& prop, const json& docs, ostream& out)
{
    if (!prop.IsInStruct && prop.ArrayDim > 1)
    {
        Printer::PrintSummary(docs, out);
        Printer::Indent(out) << "public InlineArray<" << prop.TypeName << "> "
            << prop.ManagedName << " => new(" << prop.ArrayDim
            << ", Ptr + " << prop.Offset << ", " << prop.ElementSize << ", this);"
            << endl << endl;
    }

    for (auto i = 0; i < prop.ArrayDim; i++)
    {
        auto propOffset = prop.Offset + (i * prop.ElementSize);
        auto propNameManaged = prop.ManagedName;

        // Print prop comment
        Printer::PrintSummary(docs, out);

        if (prop.ArrayDim > 1)
        {
            propNameManaged += "_";
            propNameManaged += to_string(i);
        }

        if (prop.ShouldReturnByRef)
        {
            Printer::Indent(out) << "public unsafe ref " << prop.TypeName << " "
                << propNameManaged << endl;

            Printer::PushIndent();
            Printer::Indent(out) << "=> ref BmSDK.Framework.MarshalUtil.AsRef<"
                << prop.TypeName << ">(Ptr + " << propOffset << ");" << endl;
            Printer::PopIndent();
        }
        else
        {
            // Print prop declaration
            Printer::Indent(out) << "public unsafe " << prop.TypeName << " "
                << propNameManaged << endl;

            // Print prop body
            Printer::Indent(out) << "{" << endl;
            Printer::PushIndent();
            {
                // Print prop getter (single line)
                Printer::Indent(out) << "get { ";
                {
                    // Make Ptr available locally so we can reuse the same getter code
                    if (prop.IsInStruct)
                    {
                        out << "fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; ";
                    }

                    // Booleans (stored as bitmasks) need special handling
                    if (prop.IsBool)
                    {
                        out << "return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + " << propOffset
                            << ") & " << prop.BitMask << ") != 0;";
                    }
                    else
                    {
                        out << "return BmSDK.Framework.MarshalUtil.ToManaged<"
                            << prop.TypeName << ">(Ptr + " << propOffset << ");";
                    }

                    if (prop.IsInStruct)
                    {
                        out << " };";
                    }
                }
                out << " }" << endl;

                // Print prop setter (single line)
                Printer::Indent(out) << "set { ";
                {
                    // Make Ptr available locally so we can reuse the same setter code
                    if (prop.IsInStruct)
                    {
                        out << "fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; ";
                    }

                    // Booleans (stored as bitmasks) need special handling
                    if (prop.IsBool)
                    {
                        out << "var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + "
                            << propOffset << ");";
                        out << " var newMask = value ? (currentMask | " << prop.BitMask
                            << ") : (currentMask & ~" << prop.BitMask << ");";

                        out << " BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + "
                            << propOffset << ");";
                    }
                    else
                    {
                        out << "BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + " << propOffset
                            << ");";
                    }

                    if (prop.IsInStruct)
                    {
                        out << " };";
                    }
                }
                out << " }" << endl;
            }
            Printer::PopIndent();
            Printer::Indent(out) << "}" << endl;
        }
    }
}

/// Whether the wrapper can keep the UFunction from its first call, because every object and state uses the same one.
static bool UsesCachedFunction(const FunctionInfo& func)
{
    // Final, but looked up on every call: the state RPlayerController.InKillZone has its own version of the first one,
    // and native FindFunction() overrides react to the names of the other two.
    if (func.PathName == "BmGame.RPlayerControllerCombat.GrappleOrStrikeGadgetPressed"
        || func.PathName == "BmGame.RPlayerControllerCombat.AddCombatXPBonus"
        || func.PathName == "BmGame.RPawnVillain.DelayedAwardXP")
    {
        return false;
    }

    return func.IsStatic || func.IsFinal;
}

void Printer::PrintFunction(const FunctionInfo& func, const json& docs, bool isInInterface, ostream& out)
{
    if (!isInInterface)
    {
        if (UsesCachedFunction(func))
        {
            Printer::Indent(out) << "private static BmSDK.Function __fn_" << func.ManagedName << ";" << endl;
        }
        else
        {
            Printer::Indent(out) << "private static BmSDK.FName __name_" << func.ManagedName << ";" << endl;
        }
    }

    // Print func comment
    Printer::PrintSummary(docs, out);
    auto& paramDocs = FindDocs(docs, "params");
    for (auto& param : func.Params)
    {
        if (auto& text = FindDocs(paramDocs, param.Name); text.is_string())
        {
            Printer::PrintDocElement("param", " name=\"" + param.ManagedName + "\"", text, out);
        }
    }
    if (func.HasReturnParam && docs.contains("returns"))
    {
        Printer::PrintDocElement("returns", "", docs["returns"], out);
    }

    // Print func declaration
    Printer::Indent(out) << "public unsafe ";
    if (func.IsStatic)
    {
        out << "static ";
    }
    else
    {
        if (!func.IsPrivate && !isInInterface)
        {
            if (func.IsOverride)
            {
                out << "override ";
            }
            else
            {
                out << "virtual ";
            }
        }
    }
    out << (func.HasReturnParam ? func.ReturnParam.TypeName : "void") << " ";
    out << func.ManagedName << "(";
    for (auto i = 0u; i < func.Params.size(); i++)
    {
        auto& prop = func.Params[i];

        // "out" keyword for out params
        if (prop.IsOutParam)
        {
            out << "out ";
        }

        // Print param declaration
        out << prop.TypeName << " " << prop.ManagedName;
        if (prop.IsOptionalParam && !func.ShouldSuppressOptional)
        {
            out << " = default";
        }

        if (i < func.Params.size() - 1)
        {
            out << ", ";
        }
    }
    out << ")";

    if (isInInterface) {
        out << ";" << endl;
        return;
    }
    else {
        out << endl;
    }

    // Print func body
    Printer::Indent(out) << "{" << endl;
    Printer::PushIndent();
    {
        string ptrText = func.IsStatic ? "StaticClass().DefaultObject.Ptr" : "Ptr";

        if (UsesCachedFunction(func))
        {
            // A subclass may reuse a private function's name, so search from the declaring class like for statics.
            // Public finals can't be redeclared, so "this" finds the same one without the path lookup in StaticClass().
            auto slot = "__fn_" + func.ManagedName;
            Printer::Indent(out) << "if (" << slot << "?.IsValid != true) " << slot << " = "
                << (func.IsStatic || func.IsPrivate ? "StaticClass().DefaultObject" : "this")
                << ".FindFunction(\"" << func.Name << "\", true);" << endl;
            Printer::Indent(out) << "var funcManaged = " << slot << ";" << endl;
        }
        else
        {
            // Look the function up by name like a script call, so the current state's version runs.
            // None (index 0) is never a function's name, so it marks a name that wasn't created yet.
            auto slot = "__name_" + func.ManagedName;
            Printer::Indent(out) << "if (" << slot << ".Index == 0) " << slot
                << " = new(\"" << func.Name << "\");" << endl;
            Printer::Indent(out) << "var funcManaged = this.FindFunction(" << slot << ", false);" << endl;
        }

        Printer::Indent(out) << "byte* paramsPtr = stackalloc byte[" << func.PropertiesSize << "];"
            << endl;
        for (auto i = 0u; i < func.Params.size(); i++)
        {
            auto& param = func.Params[i];

            // Don't marshal in 'out' params
            if (param.IsOutParam)
            {
                continue;
            }

            // Print
            Printer::Indent(out) << "BmSDK.Framework.MarshalUtil.ToUnmanaged("
                << param.ManagedName << ", paramsPtr + " << param.Offset
                << ");" << endl;
        }

        if (func.IsNative)
        {
            // If a state overrides this native in script, these changes have no effect and are restored below.
            Printer::Indent(out) << "var oldFlags = funcManaged.FunctionFlags;" << endl;
            Printer::Indent(out) << "var oldNative = funcManaged.iNative;" << endl;
            Printer::Indent(out)
                << "funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;"
                << endl;
            Printer::Indent(out)
                << "funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;"
                << endl;
            Printer::Indent(out) << "funcManaged.iNative = 0;" << endl;
        }

        Printer::Indent(out) << "BmSDK.Framework.GameFunctions.ProcessEvent(" << ptrText
            << ", funcManaged.Ptr, (nint)paramsPtr, 0);" << endl;

        if (func.IsNative)
        {
            Printer::Indent(out) << "funcManaged.iNative = oldNative;" << endl;
            Printer::Indent(out) << "funcManaged.FunctionFlags = oldFlags;" << endl;
        }

        // Marshal/assign out params
        for (auto i = 0u; i < func.Params.size(); i++)
        {
            auto& param = func.Params[i];

            if (param.IsOutParam)
            {
                Printer::Indent(out)
                    << param.ManagedName << " = BmSDK.Framework.MarshalUtil.ToManaged<"
                    << param.TypeName << ">(paramsPtr + " << param.Offset << ");"
                    << endl;
            }
        }

        if (func.HasReturnParam)
        {
            // Print return param declaration
            Printer::Indent(out) << "return BmSDK.Framework.MarshalUtil.ToManaged<"
                << func.ReturnParam.TypeName << ">(paramsPtr + "
                << func.ReturnParam.Offset << ");" << endl;
        }
        else
        {
            Printer::Indent(out) << "return;" << endl;
        }
    }
    Printer::PopIndent();
    Printer::Indent(out) << "}" << endl;
}

void Printer::PrintMember(const MemberInfo* member, const json& parentDocs, bool isInInterface, ostream& out)
{
    if (auto prop = dynamic_cast<const PropertyInfo*>(member))
    {
        Printer::PrintProperty(*prop, FindDocs(FindDocs(parentDocs, "properties"), prop->Name), out);
    }
    else if (auto _struct = dynamic_cast<const StructInfo*>(member))
    {
        Printer::PrintStruct(*_struct, FindDocs(FindDocs(parentDocs, "structs"), _struct->Name), out);
    }
    else if (auto _enum = dynamic_cast<const EnumInfo*>(member))
    {
        Printer::PrintEnum(*_enum, FindDocs(FindDocs(parentDocs, "enums"), _enum->Name), out);
    }
    else if (auto func = dynamic_cast<const FunctionInfo*>(member))
    {
        Printer::PrintFunction(
            *func, FindDocs(FindDocs(parentDocs, "functions"), func->Name), isInInterface, out);
    }
}

/// Prints nothing for undocumented members, so that overrides show the docs of the base member.
void Printer::PrintSummary(const json& docs, ostream& out)
{
    if (docs.contains("comment"))
    {
        Printer::PrintDocElement("summary", "", docs["comment"], out);
    }
}

static string EscapeXml(const string& text)
{
    auto escaped = regex_replace(text, regex("&"), "&amp;");
    escaped = regex_replace(escaped, regex("<"), "&lt;");
    return regex_replace(escaped, regex(">"), "&gt;");
}

/// Returns a different number for each way of writing a list item, or -1 for normal text.
static int GetListStyle(const string& line)
{
    static const regex styles[] = {
        regex(R"(-\s*[A-Za-z(])"),                  // - text
        regex(R"((-?[\d.f]+|[<>] ?\d+) ?[=:])"),    // 0.5 = text
        regex(R"((?!(note|see|warning|example|usage|network)\b)[a-z]\w*( \d+)? ?([:=]|--? ) ?\S)", regex::icase), // Name: text
    };

    for (auto i = 0; i < size(styles); i++)
    {
        if (regex_search(line, styles[i], regex_constants::match_continuous))
        {
            return i;
        }
    }

    return -1;
}

/// Finds the list at the end of a paragraph. Returns `end` if there is none or if it's unclear where its items end.
static size_t FindListStart(const vector<string>& lines, size_t begin, size_t end)
{
    auto style = GetListStyle(lines[end - 1]);
    auto start = end;
    while (start > begin && GetListStyle(lines[start - 1]) == style)
    {
        start--;
    }

    for (auto i = begin; i < start; i++)
    {
        if (GetListStyle(lines[i]) == style)
        {
            return end;
        }
    }

    return style >= 0 && end - start > 1 ? start : end;
}

void Printer::PrintDocElement(string tag, string attributes, string text, ostream& out)
{
    // XML joins lines, which is right for wrapped text but not for these
    static const regex newLineStart(R"(-|\d+[.)]\s|[\d.f]+\s?[=:]|(note|see|warning):)", regex::icase);

    vector<string> lines;
    istringstream stream(text);
    for (string line; getline(stream, line);)
    {
        lines.push_back(line);
    }

    Printer::Indent(out) << "/// <" << tag << attributes << ">" << endl;
    for (size_t begin = 0; begin < lines.size();)
    {
        size_t end = find(lines.begin() + begin, lines.end(), "") - lines.begin();
        auto listStart = end > begin ? FindListStart(lines, begin, end) : end;

        for (auto i = begin; i < listStart; i++)
        {
            auto needsBreak = i > begin && regex_search(lines[i], newLineStart, regex_constants::match_continuous);
            Printer::Indent(out) << "/// " << (needsBreak ? "<br/>" : "") << EscapeXml(lines[i]) << endl;
        }

        if (listStart < end)
        {
            Printer::Indent(out) << "/// <list type=\"bullet\">" << endl;
            for (auto i = listStart; i < end; i++)
            {
                auto item = regex_replace(lines[i], regex(R"(^-\s*)"), "");
                Printer::Indent(out) << "/// <item>" << EscapeXml(item) << "</item>" << endl;
            }
            Printer::Indent(out) << "/// </list>" << endl;
        }

        if (end < lines.size())
        {
            Printer::Indent(out) << "/// <para/>" << endl;
        }
        begin = end + 1;
    }
    Printer::Indent(out) << "/// </" << tag << ">" << endl;
}

void Printer::PrintStaticInit(const vector<ClassInfo>& classes, ostream& out)
{
    // Print usings
    Printer::Indent(out) << "using System.Collections.Generic;" << endl;
    out << endl;
    Printer::Indent(out) << "namespace BmSDK.Framework;" << endl;
    out << endl;

    // Print class declaration
    Printer::Indent(out) << "internal static partial class StaticInit" << endl;
    Printer::Indent(out) << "{" << endl;
    Printer::PushIndent();
    {
        // Print props
        Printer::Indent(out) << "private static Dictionary<string, Type> _classPathToManagedTypeMap = [];"
            << endl;
        Printer::Indent(out) << "private static Dictionary<Type, string> _managedTypeToClassPathMap = [];"
            << endl;
        out << endl;

        // Print StaticInitClasses()
        Printer::Indent(out) << "public static void StaticInitClasses()" << endl;
        Printer::Indent(out) << "{" << endl;
        Printer::PushIndent();
        {
            for (auto& _class : classes)
            {
                Printer::Indent(out) << "_classPathToManagedTypeMap[\"" << _class.PathName
                    << "\"] = typeof(" << _class.PackageNameManaged << "."
                    << _class.ManagedName << ");" << endl;

                Printer::Indent(out) << "_managedTypeToClassPathMap[typeof("
                    << _class.PackageNameManaged << "." << _class.ManagedName
                    << ")] = \"" << _class.PathName << "\";" << endl;
            }
        }
        Printer::PopIndent();
        Printer::Indent(out) << "}" << endl;
    }
    Printer::PopIndent();
    Printer::Indent(out) << "}" << endl;
}

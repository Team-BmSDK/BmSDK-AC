# Changelog

## [0.23.0](https://github.com/Team-BmSDK/BmSDK-AC/compare/v0.22.0...v0.23.0) (2027-01-02)


### ⚠ BREAKING CHANGES

* TArray.Ptr is gone, because arrays that belong to C# no longer have a fixed address. Use `fixed (void* ptr = array)` to pass an array to a native function.
* functions now receive the current value of out arguments instead of zero. Set the variable before the call if the function relies on it being zero.

### Features

* Add UE3 documentation to the generated bindings ([#166](https://github.com/Team-BmSDK/BmSDK-AC/issues/166)) (@Samuil1337) ([15e6790](https://github.com/Team-BmSDK/BmSDK-AC/commit/15e679038ba4ed704ffcbb38f68927f9185b6d68))


### Bug Fixes

* Compare generated structs by their contents ([#171](https://github.com/Team-BmSDK/BmSDK-AC/issues/171)) (@Samuil1337) ([645c99a](https://github.com/Team-BmSDK/BmSDK-AC/commit/645c99a48e92118c17df8edcbcd361f3a10e5999))
* Include inherited members in generated structs ([#159](https://github.com/Team-BmSDK/BmSDK-AC/issues/159)) (@Samuil1337) ([7d94ff1](https://github.com/Team-BmSDK/BmSDK-AC/commit/7d94ff187cfb24a4900235af84173c9a5769f6df))
* Keep arrays returned by functions valid after the call ([#168](https://github.com/Team-BmSDK/BmSDK-AC/issues/168)) (@Samuil1337) ([d6c640e](https://github.com/Team-BmSDK/BmSDK-AC/commit/d6c640ea458e674c7bb29528823c46fc95905876))
* Keep optional strings valid during the call ([#170](https://github.com/Team-BmSDK/BmSDK-AC/issues/170)) (@Samuil1337) ([210f3ac](https://github.com/Team-BmSDK/BmSDK-AC/commit/210f3ac07b5bcf11bd5d680ac5ee3c909caea1f3))
* Keep running when BmSDK.log isn't writable ([#164](https://github.com/Team-BmSDK/BmSDK-AC/issues/164)) (@Samuil1337) ([131a73d](https://github.com/Team-BmSDK/BmSDK-AC/commit/131a73d5a8a8371248cc088dab45493b64ff09b8))
* Pass the caller's values into out params ([#167](https://github.com/Team-BmSDK/BmSDK-AC/issues/167)) (@Samuil1337) ([80b5709](https://github.com/Team-BmSDK/BmSDK-AC/commit/80b57090c2f1b88304954e77047fb5e527264e3c))
* Use the aligned size for generated structs ([#156](https://github.com/Team-BmSDK/BmSDK-AC/issues/156)) (@Samuil1337) ([0a6b304](https://github.com/Team-BmSDK/BmSDK-AC/commit/0a6b3044ef4046f33a72dc5daf4b512c7516d807))
* Wrap objects created before their class is registered ([#162](https://github.com/Team-BmSDK/BmSDK-AC/issues/162)) (@Samuil1337) ([6cfa5e0](https://github.com/Team-BmSDK/BmSDK-AC/commit/6cfa5e0630d2d8961a8496eae983792c8428d127))


### Performance Improvements

* Cache function lookups in generated bindings ([#160](https://github.com/Team-BmSDK/BmSDK-AC/issues/160)) (@Samuil1337) ([6f93af4](https://github.com/Team-BmSDK/BmSDK-AC/commit/6f93af49f1089dc34394af3598f4b594f4429ff2))

## [0.22.0](https://github.com/Team-BmSDK/BmSDK-AC/compare/v0.21.0...v0.22.0) (2026-12-17)


### ⚠ BREAKING CHANGES

* redirects whose parameters or return type don't match the original method are no longer registered. This was always required, but e.g. a void redirect of a function with a return value used to run.
* Some native functions aren't generated anymore because calling them would crash the game (they don't have a backing implementation). Mods couldn't have used them but the API surface does change here.
* calls from C# now run the version of a function for the object's current state, so mods that relied on the class-level version may behave differently.

### Features

* Make function calls and redirects state-aware ([#147](https://github.com/Team-BmSDK/BmSDK-AC/issues/147)) (@Samuil1337) ([5aa9623](https://github.com/Team-BmSDK/BmSDK-AC/commit/5aa962367bd01c9b48f4ee884a2310e8cc1227b3))


### Bug Fixes

* Don't generate unreferenced functions ([#150](https://github.com/Team-BmSDK/BmSDK-AC/issues/150)) (@Samuil1337) ([29039ba](https://github.com/Team-BmSDK/BmSDK-AC/commit/29039ba6a03a4748d83507c22ef18c3f720dae98))
* Emit portable PDBs for compiled mods ([#152](https://github.com/Team-BmSDK/BmSDK-AC/issues/152)) (@Samuil1337) ([1883c32](https://github.com/Team-BmSDK/BmSDK-AC/commit/1883c321572545aef52e54bfba88eba6ab1b6bf4))
* Give objects created with new() one wrapper ([#149](https://github.com/Team-BmSDK/BmSDK-AC/issues/149)) (@Samuil1337) ([ec3f612](https://github.com/Team-BmSDK/BmSDK-AC/commit/ec3f612103b55e46268fdd6f8bdbfba73fb17ad7))
* Harden BmSDK.Host and fix its Release build ([#151](https://github.com/Team-BmSDK/BmSDK-AC/issues/151)) (@Samuil1337) ([c1785a9](https://github.com/Team-BmSDK/BmSDK-AC/commit/c1785a9b30376b30a27f2d4d82685d6766889a51))
* Make redirects safe for out params, nesting and shared functions ([#153](https://github.com/Team-BmSDK/BmSDK-AC/issues/153)) (@Samuil1337) ([1972c91](https://github.com/Team-BmSDK/BmSDK-AC/commit/1972c918613ff80f9b13bed93700f3144fc14c31))

## [0.21.0](https://github.com/Team-BmSDK/BmSDK-AC/compare/v0.20.2...v0.21.0) (2026-09-12)


### Features

* Introduce and release an installer .exe for BmSDK ([#145](https://github.com/Team-BmSDK/BmSDK-AC/issues/145)) ([fa41f69](https://github.com/Team-BmSDK/BmSDK-AC/commit/fa41f69c0bbe6f3893e42f14f8749694af59b9df))

## [0.20.2](https://github.com/Team-BmSDK/BmSDK-AC/compare/v0.20.1...v0.20.2) (2026-09-12)


### Bug Fixes

* Prevent loaded DLC from being cleared by the menu ([#141](https://github.com/Team-BmSDK/BmSDK-AC/issues/141)) ([e4a110b](https://github.com/Team-BmSDK/BmSDK-AC/commit/e4a110ba507f938402b20b389e1ed6cd5fc8502d))

## [0.20.1](https://github.com/Team-BmSDK/BmSDK-AC/compare/v0.20.0...v0.20.1) (2026-09-12)


### Bug Fixes

* Load .inis from DLC bundles ([#139](https://github.com/Team-BmSDK/BmSDK-AC/issues/139)) ([2ff034e](https://github.com/Team-BmSDK/BmSDK-AC/commit/2ff034e64f36b8b4500d55ca728cb3cb38d8f409))

## [0.20.0](https://github.com/Team-BmSDK/BmSDK-AC/compare/v0.19.0...v0.20.0) (2026-09-11)


### Features

* Add TArray.AsSpan() for ref access ([#138](https://github.com/Team-BmSDK/BmSDK-AC/issues/138)) ([cf2dd7c](https://github.com/Team-BmSDK/BmSDK-AC/commit/cf2dd7cc9252ab0b127913b1a323e2fb17485d62))
* Load DLC bundles on startup ([#136](https://github.com/Team-BmSDK/BmSDK-AC/issues/136)) ([35ba46b](https://github.com/Team-BmSDK/BmSDK-AC/commit/35ba46b46c7ce09e89945a0ac8de31eaf06a9c0c))

## [0.19.0](https://github.com/Team-BmSDK/BmSDK-AC/compare/v0.18.0...v0.19.0) (2026-09-09)


### Features

* Support Steam copies of Arkham City ([#133](https://github.com/Team-BmSDK/BmSDK-AC/issues/133)) ([74048ab](https://github.com/Team-BmSDK/BmSDK-AC/commit/74048ab8aa7d38340451c28ffb1ea3af00d5636a))

## [0.18.0](https://github.com/Team-BmSDK/BmSDK-AC/compare/v0.17.2...v0.18.0) (2026-08-23)


### Features

* Fall back to next known super in case of unknown class ([#131](https://github.com/Team-BmSDK/BmSDK-AC/issues/131)) ([acb7a26](https://github.com/Team-BmSDK/BmSDK-AC/commit/acb7a26e04ea5235c7f7adb3cc421ee21089a72b))

## [0.17.2](https://github.com/Team-BmSDK/BmSDK-AC/compare/v0.17.1...v0.17.2) (2026-07-10)


### Bug Fixes

* Fix scripts not being loaded since host update ([#127](https://github.com/Team-BmSDK/BmSDK-AC/issues/127)) ([5bb7ecb](https://github.com/Team-BmSDK/BmSDK-AC/commit/5bb7ecbe68400c715bb5da0bbf9da6287b7f67ed))
* **input:** Fix OnKeyDown not firing when run through Steam ([#125](https://github.com/Team-BmSDK/BmSDK-AC/issues/125)) ([6f311a0](https://github.com/Team-BmSDK/BmSDK-AC/commit/6f311a02ebcc405e4255bbfef9e40a24698eaf67))

## [0.17.1](https://github.com/Team-BmSDK/BmSDK-AC/compare/v0.17.0...v0.17.1) (2026-07-10)


### Bug Fixes

* **host:** Use hostfxr_initialize_for_dotnet_command_line for self-contained support ([#122](https://github.com/Team-BmSDK/BmSDK-AC/issues/122)) ([fc369cb](https://github.com/Team-BmSDK/BmSDK-AC/commit/fc369cb06cd624aab946565f83b8fa8e72a291a1))

## [0.17.0](https://github.com/Team-BmSDK/BmSDK-AC/compare/v0.16.0...v0.17.0) (2026-07-09)


### Features

* Allow intrinsic classes to contain properties ([#115](https://github.com/Team-BmSDK/BmSDK-AC/issues/115)) ([1d7c52e](https://github.com/Team-BmSDK/BmSDK-AC/commit/1d7c52e8076a96d3cba4a4431dda5f2c0a6efa3e))

## [0.16.0](https://github.com/Team-BmSDK/BmSDK-AC/compare/v0.16.0...v0.16.0) (2026-06-24)


### Features

* Add further helper functions to InlineArray ([#105](https://github.com/Team-BmSDK/BmSDK-AC/issues/105)) ([300eb74](https://github.com/Team-BmSDK/BmSDK-AC/commit/300eb74464853cd240f282befcb3d763b9fc01c3))
* Allow a function to global redir multiple types ([#108](https://github.com/Team-BmSDK/BmSDK-AC/issues/108)) ([fa0c807](https://github.com/Team-BmSDK/BmSDK-AC/commit/fa0c807a9ba4d72393b8462433a111185c8b3eec))
* Make GetPlayerPawn() return null ([#107](https://github.com/Team-BmSDK/BmSDK-AC/issues/107)) ([b28001c](https://github.com/Team-BmSDK/BmSDK-AC/commit/b28001c5afaa228eb878b28c0c2e6491c3c4b3da))
* Make GetSC return null instead of throwing ([#106](https://github.com/Team-BmSDK/BmSDK-AC/issues/106)) ([f4e7b1a](https://github.com/Team-BmSDK/BmSDK-AC/commit/f4e7b1a3756acb73f36f502997ac4e58aeeecb0e))
* Set "BATMAN2" macro for scripts ([#109](https://github.com/Team-BmSDK/BmSDK-AC/issues/109)) ([e2f71cf](https://github.com/Team-BmSDK/BmSDK-AC/commit/e2f71cfc40fe1c695aadb4dbdc9e29556942d233))


### Bug Fixes

* Logic bug in Guards.Bounds() ([4ca0dd6](https://github.com/Team-BmSDK/BmSDK-AC/commit/4ca0dd683d004b62d03d8077f8e99e1b1bbf193a))

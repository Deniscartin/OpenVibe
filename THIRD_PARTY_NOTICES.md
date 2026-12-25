# Third-party material

OpenVibe's own code is under the [MIT licence](LICENSE). It also includes the material below.

## ViceHook (MIT)

The guides in `src/OpenVibe/Docs/` (every `.md` file except `lessons.md`), `vh.d.lua`, `natives.lua` and `animation-clips.txt` come from [ViceHook](https://github.com/0x000NULL/vicehook). `animation-clips.txt` was extracted from its `menu/cliplist.h`; links in the guides may point to pages that are not included here.

> MIT License
> 
> Copyright (c) 2026 Ethan Aldrich
> 
> Permission is hereby granted, free of charge, to any person obtaining a copy
> of this software and associated documentation files (the "Software"), to deal
> in the Software without restriction, including without limitation the rights
> to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
> copies of the Software, and to permit persons to whom the Software is
> furnished to do so, subject to the following conditions:
> 
> The above copyright notice and this permission notice shall be included in all
> copies or substantial portions of the Software.
> 
> THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
> IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
> FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
> AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
> LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
> OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
> SOFTWARE.

## GTA VI NativeDB (CC BY 4.0)

The names and signatures in `natives.lua` and `vh.d.lua` were made by ViceHook from the GTA VI NativeDB of ScriptHook VI (`github.com/modpapi/scripthook-vi`, no longer online), licensed under [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/). ViceHook adapted them; OpenVibe includes its version. The licence covers only the rights its contributors hold in the database, and grants nothing over GTA VI or other Rockstar Games or Take-Two material or trademarks.

## Libraries

Fetched from NuGet when building and included in the released program:

| Library | Licence |
|---|---|
| [Anthropic C# SDK](https://github.com/anthropics/anthropic-sdk-csharp), Copyright 2023 Anthropic, PBC | [Apache 2.0](https://www.apache.org/licenses/LICENSE-2.0) |
| [KeraLua](https://github.com/nlua/KeraLua), Copyright Vinicius Jarina | [MIT](https://github.com/nlua/KeraLua/blob/main/LICENSE) |
| [Lua](https://www.lua.org/license.html), Copyright 1994-2026 Lua.org, PUC-Rio | MIT |
| [.NET runtime, WPF and System.Speech](https://github.com/dotnet/runtime), Copyright .NET Foundation and Contributors | [MIT](https://github.com/dotnet/runtime/blob/main/LICENSE.TXT) |

ViceHook and Kerosene themselves are not included: OpenVibe downloads them from their official GitHub releases when you ask it to.

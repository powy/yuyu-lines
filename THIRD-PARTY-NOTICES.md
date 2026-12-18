# Third-party notices

yuyu-lines is licensed under the GNU AGPL v3.0 or later (see [LICENSE](LICENSE)).
It includes or depends on the following third-party work.

## Avarice

- Project: https://github.com/PunishXIV/Avarice
- Used for: the idea of drawing range rings with Pictomancy, and the full-screen,
  click-through overlay window setup in `Drawing/OverlayWindow.cs`, which is
  adapted from Avarice's `Canvas` and `PictomancyRenderer`.
- License: BSD 3-Clause, reproduced below.

Avarice's authors do not endorse or promote yuyu-lines.

```
BSD 3-Clause License

Copyright (c) 2023, Puni.sh

Redistribution and use in source and binary forms, with or without
modification, are permitted provided that the following conditions are met:

1. Redistributions of source code must retain the above copyright notice, this
   list of conditions and the following disclaimer.

2. Redistributions in binary form must reproduce the above copyright notice,
   this list of conditions and the following disclaimer in the documentation
   and/or other materials provided with the distribution.

3. Neither the name of the copyright holder nor the names of its
   contributors may be used to endorse or promote products derived from
   this software without specific prior written permission.

THIS SOFTWARE IS PROVIDED BY THE COPYRIGHT HOLDERS AND CONTRIBUTORS "AS IS"
AND ANY EXPRESS OR IMPLIED WARRANTIES, INCLUDING, BUT NOT LIMITED TO, THE
IMPLIED WARRANTIES OF MERCHANTABILITY AND FITNESS FOR A PARTICULAR PURPOSE ARE
DISCLAIMED. IN NO EVENT SHALL THE COPYRIGHT HOLDER OR CONTRIBUTORS BE LIABLE
FOR ANY DIRECT, INDIRECT, INCIDENTAL, SPECIAL, EXEMPLARY, OR CONSEQUENTIAL
DAMAGES (INCLUDING, BUT NOT LIMITED TO, PROCUREMENT OF SUBSTITUTE GOODS OR
SERVICES; LOSS OF USE, DATA, OR PROFITS; OR BUSINESS INTERRUPTION) HOWEVER
CAUSED AND ON ANY THEORY OF LIABILITY, WHETHER IN CONTRACT, STRICT LIABILITY,
OR TORT (INCLUDING NEGLIGENCE OR OTHERWISE) ARISING IN ANY WAY OUT OF THE USE
OF THIS SOFTWARE, EVEN IF ADVISED OF THE POSSIBILITY OF SUCH DAMAGE.
```

## Pictomancy

- Project: https://github.com/sourpuh/ffxiv_pictomancy
- Used for: drawing shapes in the game world (NuGet package `Pictomancy`).
- License: GNU AGPL v3.0 or later. This is why yuyu-lines is AGPL too.

## Dalamud

- Project: https://github.com/goatcorp/Dalamud
- Used for: the plugin framework and build SDK (`Dalamud.NET.Sdk`).
- License: GNU AGPL v3.0.

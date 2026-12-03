# Credits and acknowledgments

Suikoden and original art, audio, text, characters and other game content belong
to their respective owners, including KONAMI. This independent fan project is
not affiliated with or endorsed by KONAMI. Players must own the game legitimately.
No game asset, binary or generated game assembly is supplied. Screenshots depict
the proprietary game, not MIT-licensed mod artwork.

## Reference research

- [Suikoden Fix](https://github.com/d3xMachina/Suikoden-Fix), d3xMachina: recovery,
  packed charges, loading and scoped multiplier guidance. Studied commit
  c7622f50119d9d702a73e6afed02d8141ede1726; MIT notice retained.
- [PKCore / Project Kyaro research](https://github.com/faospark/PKCore): GSD2/war
  integration guidance. Studied commit7e1666ad161d8810c2f4db2876eed4cf556ec851;
  repository MIT notice retained. Generated game listings are not redistributed
  or treated as proof of native behaviour.
- [S2 Character Mod](https://github.com/makotech222/S2_Character_Mod), makotech222:
  character/compatibility research. Studied commit
  be1993949a78f9aae026ebe78a1846e7e0b7e845; MIT notice retained.

These mods are not bundled or required. Compatibility with our installed game
was checked independently.

## Runtime and development

- [S2Tower — Tower of Circulating Paths](https://www.nexusmods.com/suikoden1and2hdremaster/mods/34),
  **dimirkoden**: separate dependency for the real walkable Sajah dungeon,
  room artwork, map repairs, guardians, orbs and New Game+. Reviewed 0.9.0.
  Its code and assets are not bundled, relicensed under MIT or redistributed here.
  [Installation and evidence](docs/S2TOWER-INTEGRATION.md).

- [BepInEx](https://github.com/BepInEx/BepInEx), LGPL2.1: loader, installed separately.
- [Il2CppInterop](https://github.com/BepInEx/Il2CppInterop), LGPL3: local interoperation.
- [HarmonyX](https://github.com/BepInEx/HarmonyX), MIT, building on
  [Harmony](https://github.com/pardeike/Harmony): runtime patches.
- Microsoft .NET and original Unity/game dependencies are referenced locally.

The project owner supplied design direction, protected saves and user-controlled
acceptance sessions. Historical hunt-debug screenshots were supplied by the user.
Codex assisted implementation, inspection, documentation and automated checks.
Human gameplay evidence is separated from native and generated fixtures.
See [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md).

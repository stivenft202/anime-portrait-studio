# Unity sin Portraits Library — solo creador de perfil (2026-12-09)

Carpeta `unity/` de la rama de GitHub `asset-store-perfil-sin-library`
(paquete Unity «Anime Half Portrait Studio», $29.99, solo creador de
perfil). No se subió nada a Drive ni a Unity: Stiven debe probarlos
en Unity en su PC. El programa Linux conserva su biblioteca; quitar
el Library es solo para el paquete Unity.

## Archivos incluidos (9 .cs)

- `PortraitCreator.cs`, `PortraitData.cs`, `PortraitDemo.cs`,
  `PortraitExporter.cs`, `PortraitPalette.cs`, `PortraitRecipe.cs`,
  `PortraitRecipeAsset.cs`, `PortraitView.cs`
  — copiados de `anime-portrait-studio/unity_cancelar_frontal_2026-12-02/`
  (set del creador de perfil tras cancelar el frontal; incluye edad
  Young/Elderly). Ninguno referenciaba el Library.
- `PortraitSetupAssistant.cs`
  — tomado del vigente local
  `portraits_library_2026-12-02/unity/PortraitSetupAssistant.cs`
  (2026-12-08, con filas P01–P96) y recortado: fuera las constantes
  `LibraryDataPath`/`LibraryTexturesFolder`, la tabla `LibraryRows`
  (P01–P96), `CreateOrUpdateLibraryData()`, `LoadLibrarySprite()`, el
  bucle de texturas Library en `AllTexturePaths()`, la creación del
  objeto «Portraits Library»/`PortraitLibraryGallery` en
  `CreateCreatorScene()` y los textos de la galería en los diálogos.
  Verificación: el resultado es idéntico al
  `PortraitSetupAssistant.cs` anterior al Library
  (unity_cancelar_frontal_2026-12-02) salvo 3 líneas en blanco, o sea
  no se perdió ningún cambio ajeno a la galería.

## Archivos que NO van (borrar del paquete Unity)

- `PortraitLibraryGallery.cs` y `PortraitLibraryData.cs` (no incluidos).
- Carpeta de texturas `Assets/PortraitKit/Textures/Library/` (P01–P96).
- Asset generado `Assets/PortraitKit/Data/PortraitLibrary.asset` si existe.
- En la escena ya creada, el objeto «Portraits Library» si quedó:
  re-correr **Tools > Portrait Kit > Create Creator Scene** con estos
  scripts regenera la escena solo con el creador de perfil.

## Verificación hecha en Linux

- `grep -i "library|biblioteca|favorit|P01|P96"` sobre los 9 .cs: cero
  referencias.
- Llaves balanceadas en los 9 archivos.

## Limitación honesta

**No compilado en Unity**: en esta máquina Linux no hay Unity. El set
.cs vigente completo del paquete que vive en Drive/PC de Stiven no se
pudo contrastar archivo por archivo desde aquí; estos 9 son los que se
pudieron identificar con certeza en local. Stiven debe copiarlos a su
proyecto, borrar los archivos de Library listados arriba, re-correr
Create Creator Scene y dar Play para confirmar que compila y que el
creador de perfil funciona sin la pestaña PORTRAITS LIBRARY.

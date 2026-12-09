# Anime Half Portrait Studio — paquete Unity sin Library

**Anime Half Portrait Studio** (Remainder Studios), precio previsto
para Unity Asset Store: **$29.99**.

Esta carpeta `unity/` contiene los scripts del paquete Unity en su
versión **solo creador de perfil por capas, sin Portraits Library**:
no hay galería de retratos listos, ni filtros, ni favoritos.

> El programa Linux (`version-linux/`) **no se tocó**: conserva su
> biblioteca completa (`assets/Library/`, P01–P24) y su galería.
> Quitar el Library es solo para el paquete Unity de la Asset Store.

## Contenido

- 9 scripts `.cs`: `PortraitCreator.cs`, `PortraitData.cs`,
  `PortraitDemo.cs`, `PortraitExporter.cs`, `PortraitPalette.cs`,
  `PortraitRecipe.cs`, `PortraitRecipeAsset.cs`,
  `PortraitSetupAssistant.cs` y `PortraitView.cs`.
  Ninguno referencia el Library (verificado por grep: cero
  referencias).
- `README_UNITY_SIN_LIBRARY.md` — nota técnica de cómo se preparó
  este set y qué se recortó de `PortraitSetupAssistant.cs`.

## Qué borrar del proyecto Unity

Al aplicar este paquete sobre el proyecto Unity que sí tenía Library,
borrar:

- `Assets/PortraitKit/Textures/Library/` (retratos P01–P96).
- `Assets/PortraitKit/Data/PortraitLibrary.asset` (si existe).
- `PortraitLibraryGallery.cs` y `PortraitLibraryData.cs`.
- En la escena ya creada, el objeto «Portraits Library» si quedó.

## Después de copiar los scripts

1. Re-correr **Tools > Portrait Kit > Create Creator Scene** para
   regenerar la escena solo con el creador de perfil.
2. Dar **Play** y confirmar que compila y que el creador de perfil
   funciona sin la pestaña PORTRAITS LIBRARY.

## Limitación honesta

Unity no compila en Linux: estos scripts no se compilaron aquí.
Stiven debe probarlos en Unity en su PC antes de subir el paquete a
la Asset Store.

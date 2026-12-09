# Botón PORTRAITS LIBRARY — causa y arreglo (2026-12-09)

Causa: los 9 scripts de esta rama ya no crean el botón (grep Library/Gallery = 0), pero Drive/Unity seguía con el PortraitSetupAssistant.cs viejo con Library (54.348 bytes, md5 fdcc1e264d91d4999031cee61e468964, del 2026-12-08) más PortraitLibraryGallery.cs y PortraitLibraryData.cs. Al sincronizar desde Drive y re-correr Create Creator Scene, el código viejo recreaba el objeto/botón PORTRAITS LIBRARY.

Arreglo aplicado 2026-12-09:
- Drive: PortraitSetupAssistant.cs reemplazado por el recortado de esta rama (31.030 bytes, md5 123aa8896e287b2ab86f340e7b4bfa79, verificado descargando de vuelta).
- Drive: PortraitLibraryGallery.cs, PortraitLibraryData.cs y sus .meta enviados a la papelera (recuperables).
- Los otros 8 scripts ya eran idénticos en Drive y en la rama (md5 iguales).

En la PC de Stiven: esperar la sincronización de Drive (o reemplazar PortraitSetupAssistant.cs a mano), borrar PortraitLibraryGallery.cs, PortraitLibraryData.cs, Assets/PortraitKit/Textures/Library/ y Assets/PortraitKit/Data/PortraitLibrary.asset si existen, y re-correr Tools > Portrait Kit > Create Creator Scene. La escena regenerada ya no debe mostrar PORTRAITS LIBRARY. Unity no se compila en Linux: el Play de Stiven es la prueba.

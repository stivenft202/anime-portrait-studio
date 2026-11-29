# Reglas del método See-through — Anime Portrait Studio

Fecha: 2026-11-29. Rama: `metodo-seethrough` (desde `main` de3d8e7f; no se tocan `main` ni `edad-ancianos`).

## Idea del método

Las referencias se generan ya con la geometría fija. See-through separa cada referencia en capas y las capas se fusionan a **solo dos**: cabeza (rostro + cabello + cuello) y torso (ropa). El lienzo de trabajo es el de la referencia: **1024×1024**. Las capas **no se escalan**; solo se admite microtraslación de pocos píxeles si el cuello queda corrido.

## Lienzo y medidas fijas

- Lienzo: 1024×1024 px = 27,09×27,09 cm a 96 dpi (1 px = 0,02646 cm).
- Centro horizontal: x=512 (13,55 cm).
- Coronilla: y=61 (6 %; 1,62 cm).
- Ojos: y=307 (30 %; 8,13 cm).
- Barbilla: y=451 (44 %; 11,93 cm).
- Inicio de hombros: y=573 (56 %; 15,17 cm).
- Ancho de cabeza: 348 px (34 %; 9,21 cm), de x=338 a x=686.
- Ancho de cuello: 113 px (11 %; 2,98 cm), de x=456 a x=568, lados verticales.
- Extensión de hombros: 799 px (78 %; 21,14 cm), de x=113 a x=911.
- Torso recortado a medio pecho, llenando la parte baja del lienzo.
- Interfaz cabeza/torso: la línea de clavícula común queda sobre el inicio de hombros (y≈573); la cabeza termina ahí y el torso empieza ahí.

## Tolerancias

- Centro x: ±8 px.
- Coronilla: ±12 px. Ojos: ±8 px. Barbilla: ±10 px.
- Ancho de cuello: ±10 px. Línea de hombros: ±12 px.
- Microtraslación permitida al fusionar: máximo ±6 px en x o y. Sin escala, sin rotación.
- La referencia que se salga de tolerancia se regenera; no se corrige pintando.

## Verificación de las 4 referencias (2026-11-29)

- Las 4 miden 1024×1024 RGB, fondo blanco, un solo personaje centrado (centro del personaje x=512–513 en las 4).
- 1: pelo negro liso con flequillo + suéter mostaza.
- 2: bob rubio ceniza + chaqueta de jean sobre camiseta blanca.
- 3: coleta alta castaña + hoodie vinotinto.
- 4: trenzas moradas + cárdigan coral sobre top blanco.
- Geometría visual consistente: mismo cuello, misma barbilla y mismos hombros; sirven para separar y mezclar cabeza y torso.

## Tonos muestreados (hexadecimal)

Muestreo por mediana/dominantes sobre las referencias; son referencia de estilo, no paleta obligatoria.

- Piel (mediana): ref1 #FDD5BB · ref2 #F6D7C3 aprox. visual · ref3 #EDB197 · ref4 #EFB6A1.
- Pelo: ref1 #101010–#303030 · ref2 #D0B090 · ref3 #703030 · ref4 #503050.
- Ropa: ref1 #F0B030 (mostaza) · ref2 #5070B0 (jean) · ref3 #701030 (vinotinto) · ref4 #F07070 (coral).
- Ojos: marrón grande en las 4; sin maquillaje, sin joyas ni accesorios.

## Estilo fijo

Anime 2D moderno, retrato de busto perfectamente frontal y simétrico, mirada a cámara, expresión neutra, boca cerrada. Cel shading plano, línea fina limpia, sombras suaves, sin degradados en la piel. Piel clara, ojos marrones grandes, nariz pequeña, cejas naturales. Pelo detrás de los hombros con algunos mechones delante, nunca tapando cara, orejas ni el frente del cuello. Ropa casual con escote simple que deja el cuello completo visible; sin bufandas, cuellos altos, logos ni texto. Fondo blanco sólido, sin escenario, sin manos ni brazos levantados, luz de estudio pareja.

## Proceso

1. Generar referencias con el prompt maestro (abajo), mismo modelo y 1024×1024 en todo el lote.
2. Medir barbilla, ancho y centro del cuello y altura de hombros; regenerar la que se salga de tolerancia.
3. Separar con See-through en Kaggle (GPU solo para See-through, excepción vigente de Stiven).
4. Fusionar las capas de See-through a dos: cabeza y torso, en 1024×1024, sin escalar; microtraslación ≤6 px solo si el cuello queda corrido.
5. Probar las 16 mezclas (4 cabezas × 4 torsos) sobre fondo oscuro y claro.
6. Auditorías: Paula Píxel (medidas y técnica) y Valentina Zoom (visual). Solo esos dos agentes, para ahorrar tokens.
7. Video de la prueba. Nada se integra ni se sube fuera de la rama y el Word de reglas sin orden de Stiven.

## Prompt maestro (inglés, listo para pegar)

Generate a batch of 4 separate images of young adult women, one character per image. Use exactly this assigned variety, one combo per image, in this order:

Image 1: long straight black hair with straight bangs; mustard yellow knit sweater.
Image 2: short ash-blonde bob haircut ending above the shoulders; open denim jacket over a plain white t-shirt.
Image 3: chestnut brown hair in a high ponytail; burgundy hoodie with the hood resting down behind the shoulders.
Image 4: dark purple hair in two low braids; coral cardigan over a plain white top.

Keep every character young, natural and everyday-looking. Deliver each image separately, numbered in order.

Every image must follow these fixed rules exactly, so all characters share the same neck and proportions:

Style: modern 2D anime bust portrait, perfectly front-facing and symmetrical, looking straight at the camera, neutral calm expression, mouth closed. Flat cel shading, clean thin lineart, soft shadows, no gradients on skin. Fair skin, large brown eyes, small nose, natural eyebrows, no makeup, no jewelry, no accessories.

Fixed framing and proportions (identical in every image): square 1024x1024 canvas, character centered horizontally. Top of the head at 6% of the image height. Chin at 44% of the image height. Head width is 34% of the image width. Neck is short and centered, neck width is 11% of the image width, neck sides perfectly vertical. Shoulders start at 56% of the image height, shoulder line gently sloped, shoulders span 78% of the image width. Torso fills the bottom of the frame, cropped at mid-chest. Both ears visible at the same height. Eyes at 30% of the image height, evenly spaced, same size.

Hair rules: hair falls naturally behind the shoulders with a few strands in front of the shoulders, never covering the face, ears or the front of the neck.

Outfit rules: casual everyday clothing with a simple plain neckline that leaves the full neck visible. No scarves, no high collars touching the chin, no logos, no text, no formal suits.

Background: plain solid white background, no scenery, no props, no other characters, no hands, no raised arms. Even studio lighting, no dramatic shadows.

Prompt negativo: side view, three-quarter view, tilted head, head turned, asymmetrical pose, one shoulder higher, long neck, wide neck, cropped head, hair covering face, hair covering neck, scarf, turtleneck, high collar, choker, necklace, earrings, hat, hands, arms, multiple characters in one image, collage, grid, text, logo, watermark, realistic photo, 3D render, chibi, deformed eyes, extra ears.

## Prompts individuales (uno por uno)

Cada prompt individual repite el bloque fijo de estilo, encuadre y proporciones del prompt maestro y cambia solo pelo y ropa:

1. Long straight black hair with straight bangs, hair falling behind the shoulders with a few strands in front of the shoulders. Mustard yellow knit sweater with a simple round neckline.
2. Short ash-blonde bob haircut ending above the shoulders. Open denim jacket over a plain white t-shirt.
3. Chestnut brown hair in a high ponytail with a few loose strands beside the face. Burgundy hoodie with the hood resting down behind the shoulders.
4. Dark purple hair in two low braids resting behind the shoulders. Coral cardigan over a plain white top.

Texto completo de los 4 prompts individuales: `PROMPTS_CHATGPT_4_MUJERES.md` en la carpeta de auditoría del método.

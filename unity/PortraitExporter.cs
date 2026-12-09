using System.IO;
using UnityEngine;

namespace PortraitKit
{
    /// <summary>
    /// Renders a <see cref="PortraitView"/> off-screen at the native canvas
    /// size (1200x1600) and saves it as a PNG with transparency.
    ///
    /// The export does NOT take a screenshot: it clones the view's six
    /// layer renderers onto a private layer far away from the scene,
    /// points a temporary orthographic camera at the clone and reads the
    /// pixels back. The result is always the full-resolution portrait,
    /// whatever the view's position or scale in the scene, and the scene
    /// itself is never modified.
    ///
    /// The face export is the top 1200x1200 square of the same render
    /// (head and shoulders), handy for dialogue boxes and avatars.
    /// </summary>
    public static class PortraitExporter
    {
        /// <summary>Native canvas width of every layer, in pixels.</summary>
        public const int Width = 1200;

        /// <summary>Native canvas height of every layer, in pixels.</summary>
        public const int Height = 1600;

        /// <summary>Size of the square face export, in pixels.</summary>
        public const int FaceSize = 1200;

        // A layer almost nobody uses; the clone lives there so the export
        // camera sees it and the scene cameras do not.
        const int ExportLayer = 31;

        // Far away from any normal scene content, so even the one frame
        // the clone may exist it stays off-screen.
        static readonly Vector3 StagingPosition = new Vector3(1000f, 1000f, 0f);

        /// <summary>
        /// Exports the full 1200x1600 portrait to a PNG file.
        /// Returns true on success; on failure returns false and sets
        /// <paramref name="error"/> to a human-readable reason.
        /// </summary>
        public static bool ExportFullPng(PortraitView view, string path, out string error)
        {
            Texture2D texture = RenderPortrait(view, out error);
            if (texture == null)
                return false;
            try
            {
                WritePng(texture, path);
                return true;
            }
            catch (System.Exception exception)
            {
                error = exception.Message;
                return false;
            }
            finally
            {
                Object.DestroyImmediate(texture);
            }
        }

        /// <summary>
        /// Exports the top 1200x1200 square (face) of the portrait to a
        /// PNG file. Same return contract as
        /// <see cref="ExportFullPng(PortraitView, string, out string)"/>.
        /// </summary>
        public static bool ExportFacePng(PortraitView view, string path, out string error)
        {
            Texture2D full = RenderPortrait(view, out error);
            if (full == null)
                return false;
            try
            {
                var face = new Texture2D(FaceSize, FaceSize, TextureFormat.RGBA32, false);
                // Texture rows are bottom-up: the top square starts at
                // y = Height - FaceSize.
                face.SetPixels(full.GetPixels(0, Height - FaceSize, FaceSize, FaceSize));
                face.Apply();
                try
                {
                    WritePng(face, path);
                    return true;
                }
                finally
                {
                    Object.DestroyImmediate(face);
                }
            }
            catch (System.Exception exception)
            {
                error = exception.Message;
                return false;
            }
            finally
            {
                Object.DestroyImmediate(full);
            }
        }

        /// <summary>
        /// Renders the portrait into a new Texture2D (1200x1600, RGBA32).
        /// The caller owns the texture and must destroy it. Returns null
        /// and sets <paramref name="error"/> when the view has nothing to
        /// render.
        /// </summary>
        public static Texture2D RenderPortrait(PortraitView view, out string error)
        {
            error = null;
            if (view == null)
            {
                error = "No PortraitView given.";
                return null;
            }

            var root = new GameObject("PortraitKit Export (temporary)");
            root.transform.position = StagingPosition;
            int cloned = 0;
            cloned += CloneLayer(root.transform, view.hairBackRenderer);
            cloned += CloneLayer(root.transform, view.baseRenderer);
            cloned += CloneLayer(root.transform, view.outfitRenderer);
            cloned += CloneLayer(root.transform, view.noseRenderer);
            cloned += CloneLayer(root.transform, view.eyesRenderer);
            cloned += CloneLayer(root.transform, view.mouthRenderer);
            cloned += CloneLayer(root.transform, view.facialHairRenderer);
            cloned += CloneLayer(root.transform, view.hairFrontRenderer);
            cloned += CloneLayer(root.transform, view.accessoryRenderer);
            if (cloned == 0)
            {
                Object.DestroyImmediate(root);
                error = "The view has no layer sprites to export. Apply a character first.";
                return null;
            }

            var cameraObject = new GameObject("PortraitKit Export Camera (temporary)");
            var camera = cameraObject.AddComponent<Camera>();
            camera.transform.position = StagingPosition + new Vector3(0f, 0f, -10f);
            camera.orthographic = true;
            // Sprites import at 100 pixels per unit: the canvas is
            // 12 x 16 world units, so half the height is 8.
            camera.orthographicSize = 8f;
            camera.aspect = (float)Width / Height;
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 100f;
            camera.cullingMask = 1 << ExportLayer;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0f, 0f, 0f, 0f);

            var renderTexture = new RenderTexture(Width, Height, 24, RenderTextureFormat.ARGB32);
            Texture2D texture = null;
            try
            {
                camera.targetTexture = renderTexture;
                camera.Render();

                var previousActive = RenderTexture.active;
                RenderTexture.active = renderTexture;
                texture = new Texture2D(Width, Height, TextureFormat.RGBA32, false);
                texture.ReadPixels(new Rect(0, 0, Width, Height), 0, 0);
                texture.Apply();
                RenderTexture.active = previousActive;
            }
            finally
            {
                camera.targetTexture = null;
                renderTexture.Release();
                Object.DestroyImmediate(renderTexture);
                Object.DestroyImmediate(cameraObject);
                Object.DestroyImmediate(root);
            }
            return texture;
        }

        static int CloneLayer(Transform parent, SpriteRenderer source)
        {
            if (source == null || source.sprite == null)
                return 0;
            var go = new GameObject(source.gameObject.name);
            go.transform.SetParent(parent, false);
            go.layer = ExportLayer;
            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = source.sprite;
            renderer.color = source.color;
            renderer.sortingOrder = source.sortingOrder;
            return 1;
        }

        static void WritePng(Texture2D texture, string path)
        {
            string folder = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(folder))
                Directory.CreateDirectory(folder);
            File.WriteAllBytes(path, texture.EncodeToPNG());
        }
    }
}

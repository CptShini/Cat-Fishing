using Unity.VisualScripting;
using UnityEngine;


namespace Assets.Scripts.Helpers
{
    [RequireComponent(typeof(Camera))]
    public class CameraAspectRatio : MonoBehaviour
    {
        Vector2 resolution;
        
        void Start()
        {
            Adjust();
        }
        // Using code from https://www.youtube.com/watch?v=PClWqhfQlpU by Max O'Didily
        public void Adjust()
        {
            float targetAspect = 16f / 9f;

            float windowAspect = (float)Screen.width / (float)Screen.height;

            float scaleHeight = windowAspect / targetAspect;

            Camera camera = GetComponent<Camera>();

            if(scaleHeight < 1.0f)
            {
                Rect rect = camera.rect;

                rect.width = 1.0f;
                rect.height = scaleHeight;
                rect.x = 0;
                rect.y = (1.0f - scaleHeight) / 2.0f;
                

                camera.rect = rect;
            }
            else
            {
                float scaleWidth = 1.0f / scaleHeight;

                Rect rect = camera.rect;
                rect.width = scaleWidth;
                rect.height = 1.0f;

                rect.x = (1.0f - scaleWidth) / 2.0f;
                rect.y = 0;
                camera.rect = rect;
            }

            SetResolution();


        }

        void SetResolution()
        {
            resolution = new Vector2(Screen.width, Screen.height);
        }

        void Update()
        {
            if(resolution.x != Screen.width || resolution.y != Screen.height)
            {
                Adjust();
            }
        }
    }
}
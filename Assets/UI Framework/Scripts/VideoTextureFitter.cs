using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;
using UnityEngine.UI;

namespace UIFramework
{
    [ExecuteAlways]
    public class VideoTextureFitter : MonoBehaviour
    {
        [SerializeField] VideoPlayer videoPlayer;
        [SerializeField] RectTransform rect;
        [SerializeField] RawImage image;
        RenderTexture targetTexture;
        int width, height;

        void Start()
        {
            videoPlayer = GetComponent<VideoPlayer>();
            rect = GetComponent<RectTransform>();
            image = GetComponent<RawImage>();
            if (videoPlayer)
            {
                width = (int)rect.rect.width;
                height = (int)rect.rect.height;
                targetTexture = new(width, height, 0);
                videoPlayer.targetTexture = targetTexture;
                image.texture = targetTexture;
            }
        }

        void OnValidate()
        {
            if (videoPlayer)
            {
                width = (int)rect.rect.width;
                height = (int)rect.rect.height;
                targetTexture = new(width, height, 0);
                videoPlayer.targetTexture = targetTexture;
                image.texture = targetTexture;
            }
        }

        void Update()
        {
            int newWidth = (int)rect.rect.width;
            int newHeight = (int)rect.rect.height;
            if (newWidth != width || newHeight != height)
            {
                width = newWidth;
                height = newHeight;
                targetTexture = new(width, height, 0);
                videoPlayer.targetTexture = targetTexture;
                image.texture = targetTexture;
            }
        }
    }
}

using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace CloudSteps
{
    public sealed class SkyView : MonoBehaviour
    {
        public Transform player, sky;
        public bool cleared;
        Camera cam;
        int best;
        void Awake() { cam = GetComponent<Camera>(); }
        void LateUpdate()
        {
            if (player)
            {
                Vector3 p = transform.position;
                transform.position = new Vector3(p.x, player.position.y + 1.25f, p.z);
                best = Mathf.Max(best, Mathf.FloorToInt(player.position.y));
            }
            if (sky)
            {
                sky.position = new Vector3(transform.position.x, transform.position.y, 2);
                float h = 2f * cam.orthographicSize;
                float s = Mathf.Max(h / 5f, h * cam.aspect / 8f);
                sky.localScale = new Vector3(s, s, 1);
            }
        }
        void Update()
        {
            if (!cleared) return;
            var mouse = Mouse.current;
            var touch = Touchscreen.current;
            var key = Keyboard.current;
            if ((mouse != null && mouse.leftButton.wasPressedThisFrame) ||
                (touch != null && touch.primaryTouch.press.wasPressedThisFrame) ||
                (key != null && key.enterKey.wasPressedThisFrame))
                SceneManager.LoadScene("GameScene");
        }
        void OnGUI()
        {
            float scale = Mathf.Clamp(Screen.height / 600f, .6f, 3f);
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1));
            float w = Screen.width / scale, h = Screen.height / scale;
            var t = new GUIStyle(GUI.skin.label) { fontSize = 15, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            if (cleared)
            {
                float y = h * .50f;
                GUI.Box(new Rect(w/2-143,y-12,286,100),"");
                GUI.Label(new Rect(w/2-140,y,280,25),"CLOUD STEPS   /   SUMMIT",t);
                t.fontSize=24;
                GUI.Label(new Rect(w/2-140,y+22,280,35),"Flag reached!",t);
                t.fontSize=14;
                GUI.Label(new Rect(w/2-140,y+60,280,21),"Click anywhere to climb again",t);
            }
            else
            {
                GUI.Box(new Rect(12,12,186,32),"");
                GUI.Label(new Rect(12,12,186,32),"CLOUD STEPS   /   "+best+" m",t);
                GUI.Box(new Rect(w/2-135,h-42,270,30),"");
                GUI.Label(new Rect(w/2-135,h-42,270,30),"←  →  Move     •     Space  Jump",t);
            }
        }
    }
}

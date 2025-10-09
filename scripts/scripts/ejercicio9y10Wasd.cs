using UnityEngine;

public class ejercicio9y10Wasd : MonoBehaviour {
  public float velocidad = 1.001f;

  void Start() {
    if (velocidad < 1.0f) {
      velocidad = 1.1f;
    }
  }

  void Update() {
    if (Input.GetKeyDown(KeyCode.W)) {
      transform.Translate(Vector3.up * velocidad * Time.deltaTime);
    }
    if (Input.GetKeyDown(KeyCode.S)) {
      transform.Translate(Vector3.down * velocidad * Time.deltaTime);
    }
    if (Input.GetKeyDown(KeyCode.D)) {
      transform.Translate(Vector3.right * velocidad * Time.deltaTime);
    }
    if (Input.GetKeyDown(KeyCode.A)) {
      transform.Translate(Vector3.left * velocidad * Time.deltaTime);
    }
  }

}

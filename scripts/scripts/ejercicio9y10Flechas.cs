using UnityEngine;

public class ejercicio9y10flechas : MonoBehaviour {
  public float velocidad = 1.001f;

  void Start() {
    if (velocidad < 1.0f) {
      velocidad = 1.1f;
    }
    transform.position = new Vector3(transform.position.x, 0, transform.position.z);
  }

  void Update() {
    if (Input.GetKeyDown(KeyCode.UpArrow)) {
      transform.Translate(Vector3.up * velocidad * Time.deltaTime);
    }
    if (Input.GetKeyDown(KeyCode.DownArrow)) {
      transform.Translate(Vector3.down * velocidad * Time.deltaTime);
    }
    if (Input.GetKeyDown(KeyCode.RightArrow)) {
      transform.Translate(Vector3.right * velocidad * Time.deltaTime);
    }
    if (Input.GetKeyDown(KeyCode.LeftArrow)) {
      transform.Translate(Vector3.left * velocidad * Time.deltaTime);
    }
  }

}

using UnityEngine;

public class ejercicio8 : MonoBehaviour {
  public Vector3 mov_direccion;
  public float velocidad = 1.001f;

  void Start() {
    if (velocidad < 1.0f) {
      velocidad = 1.0f;
    }
    transform.position = new Vector3(transform.position.x, 0, transform.position.z);
  }

  void Update() {
    transform.Translate(mov_direccion * velocidad);
  }

}

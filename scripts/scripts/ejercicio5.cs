using UnityEngine;

public class ejercicio5 : MonoBehaviour {
  public Vector3 desp_cubo, desp_esfera, desp_capsula;
  Transform tf_cubo, tf_esfera, tf_capsula;

  void Start() {
    tf_cubo = GameObject.FindWithTag("cuadradito").GetComponent<Transform>();
    tf_esfera = GameObject.FindWithTag("bolita").GetComponent<Transform>();
    tf_capsula = GameObject.FindWithTag("capsulita").GetComponent<Transform>();
  }

  void Update() {
    if (Input.GetKeyDown(KeyCode.Space)) {
      tf_cubo.position += desp_cubo;
      tf_esfera.position += desp_esfera;
      tf_capsula.position += desp_capsula;
    }
  }
}

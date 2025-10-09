using UnityEngine;

public class ejercicio11 : MonoBehaviour {
  private Transform tf_cubo;
  private Transform tf_esfera;

  void Start() {
    tf_cubo = GameObject.FindGameObjectWithTag("cuboMovimiento").GetComponent<Transform>();
    tf_esfera = GameObject.FindGameObjectWithTag("bolita").GetComponent<Transform>();
  }

  void Update() {
    transform.LookAt(tf_esfera);
    Vector3 distancia = (tf_esfera.position - tf_cubo.position).normalized;
    distancia = new Vector3(distancia.x, 0, distancia.z);
    tf_cubo.position += distancia * Time.deltaTime;  
  }

}

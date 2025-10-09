using UnityEngine;

public class ejercicio13 : MonoBehaviour {
  public float velocidad;
  // Start is called once before the first execution of Update after the MonoBehaviour is created
  void Start() {

  }

  // Update is called once per frame
  void Update() {
    Vector3 angulos = transform.rotation.eulerAngles;
    angulos.y += Input.GetAxis("Horizontal") * 90 * Time.deltaTime;
    transform.rotation = Quaternion.Euler(angulos);
    if (Input.GetKey(KeyCode.UpArrow)) {
      transform.position += transform.forward * velocidad * Time.deltaTime;
    }
  }
}
using UnityEngine;

public class ejercicio6 : MonoBehaviour {
  public double velocidad = 1;

  void Start() {
  
  }

  void Update() {
    string nombre_flecha = "";
    double resultado = 0;
    if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.DownArrow)) {
      nombre_flecha = Input.GetKeyDown(KeyCode.UpArrow) ? "arriba" : "abajo";
      resultado = velocidad * Input.GetAxis("Vertical");
    }
    if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.RightArrow)) {
      nombre_flecha = Input.GetKeyDown(KeyCode.LeftArrow) ? "izquierda" : "derecha";
      resultado = velocidad * Input.GetAxis("Horizontal");
    }
    if (resultado != 0) {
      Debug.Log("Pulsada flecha " + nombre_flecha + ". Resultado: " + resultado);
      resultado = 0;
    }
  }

}

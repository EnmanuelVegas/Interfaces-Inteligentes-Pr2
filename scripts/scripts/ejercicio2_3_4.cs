// Enmanuel Vegas - Ejercicio 2

using UnityEngine;

public class Ejercicio2_3_4 : MonoBehaviour {
  public Vector3 primero;
  public Vector3 segundo;

  void Start() {
    // EJERCICIO 2
    Debug.Log("Magnitud 1: " + primero.magnitude);
    Debug.Log("Magnitud 2: " + segundo.magnitude);
    Debug.Log("Ángulo entre vectores: " + Vector3.Angle(primero, segundo));
    Debug.Log("Distancia entre vectores: " + Vector3.Distance(primero, segundo));
    if (Mathf.Abs(primero.y - segundo.y) > 0) {
      string ganador = (primero.y >= segundo.y) ? "primer" : "segundo";
      Debug.Log("El " + ganador + " vector está a una mayor altura!");    
    }
    else {
      Debug.Log("Ambos vectores están a la misma altura!");
    }
    // EJERCICIO 3
    Transform transform = GetComponent<Transform>();
    Debug.Log("Posición de la esfera: " + transform.position); 
    // EJERCICIO 4
    GameObject cuadrado = GameObject.FindWithTag("cuadradito");
    Vector3 cuadrado_pos = cuadrado.GetComponent<Transform>().position;
    float distancia = Vector3.Distance(transform.position, cuadrado_pos);
    Debug.Log("Distancia entre cuadrado y esfera es: " + distancia);
  }

  void Update() {
  
  }
}
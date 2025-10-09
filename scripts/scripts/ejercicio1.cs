// Enmanuel Vegas - Ejercicio 1

using UnityEngine;

public class Ejercicio1 : MonoBehaviour {
  private Vector3 colorVector;
  private Color currentColor;
  public Renderer objRenderer;
  public int framesToWait = 120;
  private int frameCounter = 0;

  void Start() {
    for (int i = 0; i < 3; i++) {
      colorVector[i] = Random.Range(0.0f, 1.0f);
    }
    currentColor = new Color(colorVector[0], colorVector[1], colorVector[2]);
    objRenderer = GetComponent<Renderer>();
    if (objRenderer != null) {
      objRenderer.material.color = currentColor;
    }
  }

  void Update() {
    frameCounter++;
    if (frameCounter >= framesToWait) {
      frameCounter = 0;
      // Cambiar una posición aleatoria del vector
      int idx = Random.Range(0, 3);
      colorVector[idx] = Random.Range(0.0f, 1.0f);
      currentColor = new Color(colorVector[0], colorVector[1], colorVector[2]);
      if (objRenderer != null) {
        objRenderer.material.color = currentColor;
      }
    }
  }
}
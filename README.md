# Interfaces Inteligentes - Scripts movimientos

- **Enmanuel Vegas Acosta** (alu0101281698)
- **Práctica 2**: Scripts movimientos

## Ejercicio 1

Para este ejercicio se creó un Vector3 que contiene los valores para el modelo RGB.
Cada 120 frames, se selecciona uno de ellos aleatoriamente y se le cambia su valor.
[Ver script](scripts/scripts/ejercicio1.cs)

![ejercicio1](./images/ej_1.gif)

## Ejercicio 2, 3 y 4

Se crean 3 vectores públicos asociados a la esfera y se calculan los valores solicitados en la práctica:
- **Ejercicio 2**: Magnitud de cada uno de ellos, el ángulo que forman, la distancia entre ambos y saber qué vector está 
en una posición más alta (tiene una mayor `y`).
- **Ejercicio 3**: Imprimir la posición de la esfera.
- **Ejercicio 4**: Determinar la distancia entre la esfera y el cubo inicial.

Para la realización de este ejercicio se han utilizado elementos como `FindWithTag()` `GetComponent<Transform>()` o `transform.position`. [Ver script](scripts/scripts/ejercicio2_3_4.cs)

![ejercicio2_3_4](./images/ej_2_3_4.gif)  

## Ejercicio 5

Para este ejercicio, se propone que cada vez que se pulse la barra de espacio, los objetos vinculados (Cubo, esfera y cápsula) se desplacen en igual distancia que la propuesta por los vectores de desplazamientos definidos en el script. Se puede lograr esto simplemente con `FindWithTag()`, `Input.GetKeyDown(KeyCode.Space)` y `GetComponent<Transform>()`. [Ver script](scripts/scripts/ejercicio5.cs)

![ejercicio5](./images/ej_5.gif)  

## Ejercicio 6

Este ejercicio se realiza de manera similar al anterior pero enriqueciendo un poco más el número de teclas involucradas. `UpArrow`, `DownArrow`, `LeftArrow` y `RightArrow` son las protagonistas. [Ver script](scripts/scripts/ejercicio6.cs)

![ejercicio6](./images/ej_6.gif)  

## Ejercicio 7

Simplemente seguir la ruta `Edit → Project Settings → Input Manager → Fire1` y modificar el campo `Positive Button`.

![ejercicio7](./images/ej_7.png)

## Ejercicio 8

En este ejercicio se han propuesto 5 casuísticas a estudiar:
- **Duplicar las coordenadas de la dirección del movimiento**: El movimiento sigue siendo el mismo pero mucho más pronunciado.

- **Duplicar la velocidad manteniendo la dirección del movimiento**: El objeto se mueve de una manera mucho más rápida y explosiva.

- **La velocidad que usas es menor que 1**: El objeto se mueve en sentido contrario.

- **La posición del cubo tiene y>0**: La posición es reestablecida a y = 0, al tratarse de una restricción inicial de nuestro script que es forzada de no cumplirse.

- **Intercambiar sistema de referencia**: Al aplicar el sistema local, el movimiento se aplica según la orientación actual del objeto.
En el sistema global, el movimiento se realiza con respecto a los ejes del mundo, sin importar la rotación u orientación del objeto en cuestión.

[Ver script](scripts/scripts/ejercicio8.cs)

![ejercicio8](./images/ej_8.gif)  

## Ejercicio 9 y 10
Se le ha asignado el script de las flechas al cubo y el de las teclas WASD a la esfera. `Time.DeltaTime` es muy útil para suavizar la cantidad de espacio recorrido entre un frame y el siguiente.

[Ver script (flechas)](scripts/scripts/ejercicio9y10Flechas.cs)  
[Ver script (wasd)](scripts/scripts/ejercicio9y10Wasd.cs)

![ejercicio9y10](./images/ej_9_10.gif)  

## Ejercicio 11 y 12
Para hacer que el cubo se mueva hacia la esfera, se ha procedido a restar los dos vectores de posiciones y normalizarlos con `Vector3.normalized`.

Por otra parte, para solventar el problema de la orientación del cubo, se ha aplicado la función `LookAt(target)`, de la clase `Transform`.
[Ver script](scripts/scripts/ejercicio11.cs)

![ejercicio11_12](./images/ej_11_12.gif)  

## Ejercicio 13
En este caso hemos tenido que utilizar otras herramientas, como los Quaterniones, 
 para lidiar con la posición del cubo.


[Ver script](scripts/scripts/ejercicio13.cs)

![ejercicio13](./images/ej_13.gif)  

# Guion para exponer la Unidad 3: estructuras lineales

## Introducción

Hola. En esta presentación voy a mostrar un programa que permite observar el funcionamiento de varias estructuras lineales y un simulador de historial de navegación. Todo se demuestra desde la pantalla y la consola; explicaré qué hace cada opción y qué resultado produce.

## Pilas

Primero veremos una pila. Agregar un elemento lo coloca arriba, y al retirar uno siempre sale el último que se agregó. Por eso, si agregamos los valores 10 y 20, el primero que sale es 20. También podemos consultar el elemento superior sin retirarlo. En la demostración se observa qué pasa cuando la pila llega a su capacidad y cómo se informa que está vacía.

## Colas

Ahora veremos dos colas. En ambas, los elementos salen en el mismo orden en que llegaron: primero en entrar, primero en salir. La cola simple usa posiciones consecutivas y, después de retirar elementos, puede dejar espacios que no aprovecha de inmediato. La cola circular vuelve a utilizar esos espacios; en pantalla se aprecia cómo puede agregarse un nuevo elemento después de retirar uno.

## Lista enlazada y estructuras dinámicas

El programa también muestra una lista cuyos elementos se pueden agregar al inicio, al final o en una posición indicada, y quitar de distintas maneras. Además, presenta una pila y una cola dinámicas: permiten agregar elementos durante la ejecución y conservan, respectivamente, el orden de salida de una pila y el de una cola.

## Comparación con colecciones de .NET

La opción de comparación enseña brevemente resultados equivalentes usando las colecciones disponibles en .NET: una pila, una cola y una lista enlazada. Sirve para observar las operaciones básicas en cada caso.

## Simulador del historial

En la ventana del historial, escribiré tres páginas y las visitaré en orden. La página más reciente queda como la actual. Al regresar, vuelvo a la página anterior; al avanzar, recupero la siguiente. Las listas muestran las páginas disponibles en cada dirección y el contador indica cuántas se conservan.

Después de regresar y visitar una página distinta, el programa elimina las páginas que habían quedado disponibles para avanzar, igual que ocurre en la navegación habitual. Por último, usaré la opción de limpiar para dejar el historial vacío.

## Cierre

Con esta demostración vimos cómo se comportan pilas, colas y listas, y cómo dos pilas permiten simular las acciones de regresar y avanzar en un historial. Gracias por su atención.

# Proyecto de estructuras lineales

Proyecto académico en C# y .NET 10 que implementa pilas y colas estáticas mediante arreglos, estructuras dinámicas enlazadas y un simulador de historial de navegación con dos pilas propias.

## Requisitos

- .NET 10 SDK
- Visual Studio 2022 actualizado o terminal compatible con `dotnet`

No se utilizan paquetes externos. Las colecciones genéricas de .NET aparecen solamente en la demostración comparativa.

## Ejecución

Desde esta carpeta:

```powershell
dotnet build LinearStructuresProject.slnx
dotnet run --project LinearStructuresUI\LinearStructuresUI.csproj
dotnet run --project LinearStructuresProject\LinearStructuresProject.csproj
dotnet run --project LinearStructuresProject\LinearStructuresProject.csproj -- --test
```

`LinearStructuresProject` muestra un menú en español para probar las estructuras y navegar el historial. La interfaz gráfica requiere Windows y se inicia con el segundo comando; ofrece un formulario Windows Forms con campo de dirección, botones de visita, regreso, avance, consulta y limpieza, además de ambas pilas visibles. El argumento `--test` ejecuta las verificaciones automatizadas.

## Organización

- `LinearStructuresProject/Static`: pila, cola simple y cola circular con arreglos.
- `LinearStructuresProject/Dynamic`: lista enlazada, pila dinámica y cola dinámica.
- `LinearStructuresProject/Applications/BrowserHistory.cs`: historial basado en dos pilas enlazadas.
- `LinearStructuresUI/`: interfaz gráfica Windows Forms del historial.
- `LinearStructuresProject/Native`: comparación breve con `Stack<T>`, `Queue<T>` y `LinkedList<T>`.
- `Evidencias/`: guía para agregar capturas de ejecuciones reales.

## Publicación

Repositorio de GitHub: [Unidad3-EstructurasLineales](https://github.com/Zommber/Unidad3-EstructurasLineales)

Videos públicos del canal del alumno: [agregar enlaces después de publicar]


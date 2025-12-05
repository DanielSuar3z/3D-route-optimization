Manual de Usuario 
# Gestor de Rutas por Google maps 3D
 
# Introducción
El presente manual tiene como objetivo proporcionar una guía detallada para la implementación de un sistema gestor de rutas utilizando mapas en 3D dentro del motor de desarrollo Unity, integrando herramientas como Cesium for Unity y Google Maps Platform. Este documento está dirigido a desarrolladores, estudiantes de ingeniería de sistemas y profesionales que deseen crear entornos tridimensionales interactivos con georreferenciación real.
El sistema propuesto permite la visualización de mapas en tres dimensiones y el trazado de rutas a partir de coordenadas geográficas, aprovechando la API de Google Maps y la tecnología de modelado geoespacial que ofrece Cesium. Su uso facilita la representación precisa de ubicaciones reales y la exploración virtual del entorno desde Unity.
A lo largo del manual se explican de forma clara y ordenada los pasos necesarios para configurar el entorno de desarrollo, conectar los servicios de Cesium y Google Maps, y personalizar el mapa con datos reales. Se incluyen también recomendaciones, solución de errores comunes y buenas prácticas para asegurar el correcto funcionamiento del sistema.
Con esta guía, el lector podrá replicar y adaptar el proyecto según sus necesidades, integrando funcionalidades adicionales si así lo requiere.
 
# Requisitos del sistema
Antes de comenzar con la implementación del gestor de rutas en mapas 3D, es fundamental verificar que se cumplan los siguientes requisitos técnicos y de software. Esto garantizará un funcionamiento óptimo del entorno de desarrollo y la correcta visualización del mapa geoespacial.
Requisitos de hardware
Recurso	Recomendación mínima
Procesador (CPU)	Intel Core i5 de 6ta generación o equivalente
Memoria RAM	8 GB (recomendado 16 GB para mejor rendimiento)
Tarjeta gráfica (GPU)	NVIDIA GeForce GTX 1050 o superior
Almacenamiento	10 GB de espacio libre
Conexión a Internet	Requerida para integración con Cesium y Google


# Requisitos de software
Software	Versión recomendada	Descripción
Unity Hub	6.1(6000.1.1.f1)	Gestor de proyectos y versiones de Unity
Unity Editor	Unity 2021.3 LTS o superior	Motor de desarrollo 3D (configurado con URP - Universal RP)
Cesium for Unity Plugin	Última versión disponible	Complemento para cargar datos geoespaciales en 3D
Visual Studio (opcional)	2019 o 2022	Editor de código para scripts en C#

 
# Procedimiento Paso a paso

Pasos para instalar el proyecto en Unity
A continuación, se mostrarán los pasos a seguir para poder instalar el proyecto en Unity correctamente.
Paso 1: Descargar y configurar Unity
Dirigirse a la página de Unity y descargar su ejecutable (https://unity.com/es/download). Luego dentro de la aplicación, instalar la versión Unity 6.1 (6000.1.1.f1)

<img width="975" height="521" alt="image" src="https://github.com/user-attachments/assets/6cd10888-1527-4c1c-a4fd-c2610ab32c61" />


Paso 2: Descargar el proyecto
Dirigirse al siguiente enlace y descargar el proyecto comprimido Algoritmo Genetico(https://drive.google.com/file/d/1fzvXEVT4a06Fbzudmrj9Tj6nqmTGpHKs/view?usp=sharing). Luego de descomprimir la carpeta y abrirla desde Unity.
 
<img width="814" height="148" alt="image" src="https://github.com/user-attachments/assets/4245a117-27ad-4710-bd2f-37172bf6202e" />


Paso 3: Elegir ubicación de origen y destino del recorrido
Dentro de la carpeta Algoritmo Genetico entrar a la subcarpeta Resources que se ubica en la ruta Algoritmo Genetico\Assets\Resources. Ahí se encuentra el archivo rutas_completas.py el cual se podrá ejecutar en cualquier IDE, de preferencia Visual Studio Code con las siguientes librerías instaladas (osmnx, matplotlib.pyplot, network, folium, random, csv) para su correcto funcionamiento. Dentro del código se digita la ubicación de origen y destino del recorrido cambiando los valores de las variables orig_point (Línea 16) y dest_point (Línea 17) con los valores de latitud y longitud, preferiblemente que inicie y termine en una carretera o andén. Este algoritmo está restringido para trabajar correctamente en un área de 750 metros o menos, el cual se podrá editar en la línea 19, el parámetro llamado dist.

<img width="975" height="598" alt="image" src="https://github.com/user-attachments/assets/37d4c58d-9c9f-4ac5-9111-9f17a5c29375" />
 
Al ejecutar este código se generarán una imagen en la que se podrá visualizar el entrenamiento del algoritmo genético y dos archivos, el primero llamado mejor_ruta.html en el que se podrá visualizar la ruta trazada en un plano 2D y el segundo llamado ruta_optima.csv que guarda cada ubicación por donde se realiza el recorrido. Estos archivos se generan automáticamente en la misma carpeta donde se está ejecutando el script, que en este caso es Algoritmo Genetico\Assets\Resources.

<img width="943" height="458" alt="image" src="https://github.com/user-attachments/assets/b5b22331-778d-4147-ae5f-532ef2fb2397" />


Explicación de los archivos generados
•	Mejor_ruta.html: es un mapa interactivo generado con la librería Folium. Este archivo es el resultado visual del algoritmo genético que busca la mejor ruta entre dos puntos geográficos definidos previamente (en este caso, ubicaciones reales dentro de Florencia, Caquetá). El archivo se abre directamente en un navegador web y contiene:
-	Un mapa base centrado en la zona donde se genera la ruta.
-	Una línea azul que representa la mejor ruta calculada, conectando los nodos seleccionados.
-	Marcadores numerados para cada punto de la ruta, los cuales incluyen información emergente (popup) al hacer clic.
Este archivo se actualiza automáticamente cada vez que se ejecuta el script, mostrando la nueva mejor ruta calculada.
 
<img width="611" height="550" alt="image" src="https://github.com/user-attachments/assets/96b391be-3d27-4fdf-b575-018ed5c45977" />

•	Ruta_optima.csv: es un archivo de texto en formato CSV (valores separados por comas) que contiene las coordenadas geográficas de la mejor ruta encontrada por el algoritmo. Este archivo puede ser abierto con programas como Excel, Google Sheets o herramientas SIG (Sistemas de Información Geográfica), permitiendo visualizar y analizar los puntos por los que pasa la ruta.
Este archivo incluye:
-	Una cabecera con los títulos de las columnas: latitud y longitud.
-	Una fila por cada punto intermedio de la ruta, ordenados desde el punto de inicio hasta el final.
-	Coordenadas en orden secuencial, que representan cada nodo de la red caminable que fue visitado al trazar la mejor ruta posible.

<img width="805" height="411" alt="image" src="https://github.com/user-attachments/assets/ae7e9230-8e30-420e-9e66-b1b4075e57f3" />

 
•	Evolucion_mejor_distancia.png: es una gráfica de línea generada por el script, que muestra cómo mejora la distancia total de la mejor ruta encontrada a lo largo de las generaciones del algoritmo genético. Es una representación visual del proceso de optimización, útil para entender el rendimiento del algoritmo y verificar que esté encontrando soluciones cada vez más eficientes.
Esta imagen incluye:
-	Una curva que representa la distancia más corta encontrada en cada generación.
-	El eje X indicando el número de generación (es decir, la iteración del algoritmo).
-	El eje Y indicando la distancia total de la mejor ruta de esa generación, medida en metros.
-	Puntos marcados sobre la línea para cada generación, permitiendo ver la evolución paso a paso.
-	Tendencia descendente esperada, lo cual indica que el algoritmo está aprendiendo y optimizando con el tiempo.
 
<img width="895" height="671" alt="image" src="https://github.com/user-attachments/assets/19337a92-485d-4f1c-a17e-dd3297644ca1" />

Uso de la aplicación

Carga de datos desde archivo CSV
Al iniciar la aplicación, el sistema carga automáticamente las coordenadas geográficas almacenadas en un archivo llamado ruta_optima.csv, el cual debe estar ubicado dentro de la carpeta Resources del proyecto (Algoritmo Genetico\Assets\Resources). Este archivo contiene una lista de puntos GPS expresados en latitud y longitud, separados por comas. El sistema interpreta estos datos, los convierte en coordenadas del mundo de Unity, y los almacena en una lista interna para su posterior uso.
 
<img width="943" height="458" alt="image" src="https://github.com/user-attachments/assets/019044cd-6f32-4417-8560-b6231a58c38a" />

Visualización de la ruta con LineRenderer
Una vez cargadas las coordenadas, el componente LineRenderer traza una línea continua que conecta todos los puntos convertidos, representando visualmente la ruta sobre el terreno o el espacio 3D. La ruta se genera a una altura constante (baseHeight = 330) para facilitar la visualización. La posición (0, 0) del mundo de Unity se corresponde con el primer punto GPS, que actúa como origen del sistema de coordenadas locales.

<img width="975" height="504" alt="image" src="https://github.com/user-attachments/assets/7b182722-7387-444e-92cb-812b6722f70c" />

Movimiento del avatar a lo largo de la ruta
El avatar se desplaza automáticamente siguiendo los puntos de la ruta trazada. El movimiento se realiza mediante interpolación lineal (Vector3.MoveTowards) a una velocidad configurable en el parámetro speed del script MovimientoCapsula.cs en el objeto PlayerCapsule. Cada vez que el avatar alcanza un punto, avanza al siguiente hasta completar el recorrido. Una vez finalizado, se desactiva el script de movimiento y se muestra un mensaje de finalización en la consola.
 

Seguimiento de la cámara (vista en trcera persona)
Si se asigna una cámara al sistema, esta seguirá al avatar desde una posición ligeramente elevada y detrás de él. La cámara mantiene una distancia y altura definidas por un vector de desplazamiento (cameraOffset), y opcionalmente puede estar siempre mirando al avatar. Esto proporciona una vista en tercera persona que permite observar el recorrido desde una perspectiva más cómoda.

Paso opcional: Cambio de altura
En caso de que la altura del avatar y de la ruta no sean los deseados se pueden modificar sus valores en sus respectivos códigos que están ubicados en Algoritmo Genetico\Assets\Scripts. 
•	Script del avatar: MovimientoCapsula.cs
 
<img width="816" height="299" alt="image" src="https://github.com/user-attachments/assets/ada81be4-b2e8-4723-a41d-02bf49c47877" />

•	Script de la ruta: RutaFinal.cs

<img width="811" height="193" alt="image" src="https://github.com/user-attachments/assets/556acb3d-4ae8-428e-9b0c-cf9ec58040a4" />
 
Navegación por la escena
Durante la ejecución del recorrido, la cámara puede estar configurada para seguir al avatar automáticamente desde una posición elevada y posterior. Si se habilita el control de cámara, el usuario podrá moverla libremente con el mouse para observar el entorno desde distintos ángulos. Esto permite una exploración más rica y personalizada del recorrido visualizado.

# Errores comunes y soluciones

API de Google Maps 
En caso de presentarse problemas con la clave API, ya sea porque la suscripción a Google Cloud ha finalizado o por cualquier otro motivo, esta puede reactivarse siguiendo los pasos que se describen a continuación:
Desde cualquier navegador, entrar a Google Maps Plataforms, crear un nuevo proyecto y tomar la API que se muestra de manera automática en pantalla:
 
<img width="975" height="474" alt="image" src="https://github.com/user-attachments/assets/50e21b44-7f17-40c0-9077-088bbe277700" />

En el mismo proyecto, adicional a las APIs que ya están habilitadas, adicional a esto se deben habilitar dos más que usaremos para los procesos geoespaciales dentro del aplicativo:
 
<img width="975" height="368" alt="image" src="https://github.com/user-attachments/assets/02587cce-2e9a-4cc2-ba65-c70628c186f8" />


<img width="722" height="601" alt="image" src="https://github.com/user-attachments/assets/9ac38547-65e5-42ee-8e63-c32bf2ca8831" />


Volvemos a Unity y creamos un TOKEN en Cesium como se muestra en la imagen:

<img width="975" height="619" alt="image" src="https://github.com/user-attachments/assets/0824e595-db88-4f61-9284-41f700882ca2" />
 
Seguimos con la creación de los objetos principales del mapa:

<img width="502" height="865" alt="image" src="https://github.com/user-attachments/assets/12c42042-413b-4906-a144-ed3d28c4e37c" />
 
Seleccionamos el objeto que se genera automáticamente y copiamos la siguiente configuración (Después de la Url se escribe la clave de la API que copiamos en un paso anterior, sin dejar ningún espacio entre el igual y la clave):

<img width="975" height="214" alt="image" src="https://github.com/user-attachments/assets/07a0945c-eac1-401b-b029-172376b0eb0b" />
 
La ruta no aparece en escena
Esto puede deberse a que el archivo ruta_optima.csv no está ubicado correctamente en la carpeta Assets/Resources, o porque el archivo no contiene datos válidos. Verifique que el archivo esté presente y que sus líneas tengan valores numéricos de latitud y longitud separados por comas. También asegúrese de que la primera línea (encabezado) esté seguida de al menos una línea de datos.
El avatar no se mueve
Si el avatar se queda estático al iniciar el recorrido, puede deberse a que no se han cargado correctamente los puntos de la ruta. Verifique que la lista de puntos (pathPoints) se haya llenado en tiempo de ejecución y que el script de movimiento (MoveAlongPath) esté habilitado. También es importante revisar la consola de Unity por posibles mensajes de error relacionados con el archivo o el componente.
La cámara no sigue al avatar
En caso de que la cámara no esté acompañando al personaje durante el recorrido, asegúrese de que el campo cameraTransform en el script haya sido asignado correctamente al objeto de la cámara en el Inspector. También verifique que el script que maneja el seguimiento esté activo y no haya sido desactivado por otros scripts.
Controles de cámara
Controles de cámara (modo libre con mouse)
En configuraciones donde la cámara se puede mover de forma independiente al avatar, el usuario cuenta con una serie de controles intuitivos para explorar libremente la escena:
•	Girar la cámara: al mover el mouse (con o sin clic derecho, dependiendo del script activo), la cámara rota alrededor del avatar o del punto de enfoque, permitiendo observar el entorno desde distintos ángulos.
•	Zoom (acercar/alejar): al usar la rueda del mouse, la cámara se acerca o se aleja del objetivo, útil para examinar detalles o tener una visión panorámica.
•	Liberar el cursor: presionando la tecla Escape, el cursor puede liberarse si está bloqueado en la vista para permitir interacciones con otros elementos del sistema o salir del modo de navegación.
Este sistema mejora significativamente la experiencia del usuario, permitiéndole realizar recorridos virtuales más inmersivos, como si estuviera dentro de una simulación turística o de análisis de campo.





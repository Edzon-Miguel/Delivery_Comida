# Bitácora de Decisiones Técnicas

## Proyecto

Plataforma de Delivery de Comida en Tiempo Real utilizando Apache Kafka y MongoDB.


# Objetivo

Documentar las principales decisiones técnicas tomadas durante el desarrollo del proyecto, justificando las tecnologías utilizadas y las mejoras implementadas para cumplir con los objetivos de procesamiento de datos en tiempo real.


# Decisión 1
## Arquitectura basada en eventos

Se decidió implementar una arquitectura basada en eventos para desacoplar la generación de pedidos del procesamiento de la información.

La aplicación web únicamente genera los pedidos y los envía hacia una API REST. Posteriormente, la API publica los eventos en Apache Kafka, permitiendo que el procesamiento ocurra de forma independiente mediante un Consumer.

Esta decisión facilita la escalabilidad del sistema y permite soportar una mayor cantidad de solicitudes sin afectar directamente la aplicación web.


# Decisión 2
## Uso de Apache Kafka

Apache Kafka fue seleccionado como plataforma de mensajería debido a su capacidad para manejar grandes volúmenes de eventos y distribuir la carga entre productores y consumidores.

Kafka actúa como intermediario entre la API y el Consumer, evitando que ambas aplicaciones dependan directamente entre sí.

Esta arquitectura permite agregar nuevos consumidores en el futuro sin modificar la aplicación generadora.


# Decisión 3
## Base de datos MongoDB

Se seleccionó MongoDB debido a que utiliza un modelo documental, facilitando el almacenamiento de pedidos sin depender de un esquema rígido.

Cada pedido se almacena como un documento independiente, lo que simplifica las consultas y el procesamiento de información.

Además, MongoDB ofrece un buen rendimiento para aplicaciones orientadas a eventos.


# Decisión 4
## Dashboard Analítico

Se implementó un Dashboard para visualizar indicadores relevantes del sistema.

Entre los indicadores desarrollados se encuentran:

- Total de pedidos.
- Total monetario.
- Pedidos por zona.
- Monto generado por zona.
- Top de restaurantes.
- Saturación por zona.

Estos indicadores permiten comprender rápidamente el comportamiento de los datos generados.


# Decisión 5
## Generación Masiva de Pedidos

Con el propósito de simular un entorno de Big Data se implementó un mecanismo para generar 1000 pedidos automáticamente.

Cada pedido contiene información aleatoria sobre:

- Usuario.
- Restaurante.
- Zona.
- Cantidad de productos.
- Monto.

Esto permitió realizar pruebas de carga y verificar el funcionamiento del sistema bajo un mayor volumen de información.


# Decisión 6
## Optimización del Historial

Inicialmente el historial cargaba todos los registros almacenados en MongoDB.

Cuando la cantidad de pedidos aumentó, el navegador comenzó a presentar retrasos debido a la gran cantidad de filas generadas.

Como solución se implementó paginación, permitiendo consultar únicamente 100 registros por página.

Esta mejora redujo significativamente el tiempo de carga y permitió que la aplicación continuara respondiendo de manera fluida aun cuando la base de datos contiene miles de pedidos.


# Decisión 7
## Experiencia del Usuario

Se incorporó un indicador visual durante la generación masiva de pedidos.

Mientras el sistema procesa la solicitud se informa al usuario que la operación continúa ejecutándose.

Al finalizar se muestra el tiempo empleado para generar la carga masiva, permitiendo evidenciar el rendimiento del sistema durante las pruebas.


# Resultados obtenidos

Durante el desarrollo del proyecto se logró integrar correctamente:

- Aplicación Web.
- API REST.
- Apache Kafka.
- Consumer.
- MongoDB.
- Dashboard.
- Historial paginado.

La arquitectura implementada permitió generar y procesar grandes cantidades de pedidos de forma estable, manteniendo un buen desempeño tanto en el procesamiento como en la visualización de la información.


# Conclusión

El proyecto permitió aplicar conceptos de Big Data mediante una arquitectura distribuida basada en eventos.

La integración de Apache Kafka y MongoDB facilitó el procesamiento de grandes volúmenes de información, mientras que la implementación de un Dashboard y un historial paginado permitió analizar los datos de forma eficiente.

Las mejoras incorporadas durante el desarrollo incrementaron el rendimiento del sistema y proporcionaron una solución capaz de soportar cargas masivas de pedidos sin afectar significativamente la experiencia del usuario.
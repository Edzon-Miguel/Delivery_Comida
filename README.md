# Plataforma de Delivery de Comida en Tiempo Real

# Ejecución del proyecto

## Requisitos

- Visual Studio 2022
- .NET 8
- MongoDB
- Apache Kafka
- Zookeeper


## Pasos

1. Iniciar MongoDB.
2. Iniciar Zookeeper.
3. Iniciar Apache Kafka.
4. Ejecutar el proyecto delivery.Api.
5. Ejecutar el proyecto delivery.Consumer.
6. Abrir la aplicación web.
7. Crear pedidos o generar pedidos masivos.
8. Visualizar el Dashboard y el Historial.

## Descripción

Este proyecto consiste en el desarrollo de una plataforma de generación y procesamiento de pedidos de comida en tiempo real utilizando una arquitectura basada en eventos.

La aplicación permite generar pedidos individuales y masivos desde una interfaz web. Los pedidos son enviados mediante una API REST hacia Apache Kafka, donde posteriormente son consumidos por un servicio independiente que procesa la información y la almacena en una base de datos MongoDB.

Finalmente, la aplicación ofrece un Dashboard interactivo con estadísticas y gráficas que permiten visualizar el comportamiento de los pedidos generados.


# Objetivo

Implementar una arquitectura distribuida capaz de soportar grandes volúmenes de datos utilizando tecnologías orientadas al procesamiento en tiempo real.


# Arquitectura del Sistema

```
   Aplicación Web

        │

        ▼

API REST (ASP.NET Core)

        │

        ▼

   Apache Kafka

        │

        ▼

     Consumer

        │

        ▼

     MongoDB

        │

        ▼

  Dashboard Web
```


# Tecnologías utilizadas

- ASP.NET Core
- C#
- HTML5
- CSS3
- JavaScript
- Apache Kafka
- MongoDB
- Chart.js
- Swagger
- Visual Studio 2022


# Funcionalidades implementadas

## Gestión de pedidos

- Creación de pedidos individuales.
- Generación masiva de 1000 pedidos.
- Generación automática de datos aleatorios.
- Validación de envío mediante API REST.


## Procesamiento

- Envío de eventos hacia Apache Kafka.
- Consumo de eventos mediante un Consumer.
- Almacenamiento de pedidos en MongoDB.
- Procesamiento de estadísticas.


## Dashboard

El Dashboard permite visualizar:

- Total de pedidos.
- Total monetario.
- Cantidad de zonas activas.
- Total de restaurantes.
- Pedidos por zona.
- Monto generado por zona.
- Top de restaurantes con mayor cantidad de pedidos.
- Saturación por zona.


## Historial

El sistema incorpora un historial completo de pedidos que incluye:

- Usuario.
- Restaurante.
- Zona.
- Monto.
- Cantidad de productos.
- Estado.
- Fecha del pedido.

Además, el historial utiliza paginación para mejorar el rendimiento cuando existen miles de registros.


# Rendimiento

Para soportar grandes cantidades de información se implementaron las siguientes mejoras:

- Generación masiva de pedidos.
- Paginación del historial.
- Dashboard con estadísticas.
- Actualización automática de información.
- Indicador visual durante la generación masiva.
- Medición del tiempo de generación de pedidos.

# Estructura del proyecto

```
delivery.Api
│
├── Controllers
├── Program.cs

delivery.Consumer
│
├── KafkaConsumerService.cs

delivery.Infraestructura
│
├── Kafka
├── Repositories

delivery.Shared
│
├── DTOs
├── Interfaces
├── Models
```

---

# Características de Big Data implementadas

- Arquitectura basada en eventos.
- Productor y consumidor desacoplados.
- Procesamiento mediante Apache Kafka.
- Almacenamiento documental utilizando MongoDB.
- Generación masiva de datos.
- Dashboard analítico.
- Escalabilidad mediante paginación.
- Procesamiento de estadísticas.

---

# Autor

Proyecto desarrollado como proyecto final para la asignatura de Big Data.

Desarrollado por:

- Edzon Rivera
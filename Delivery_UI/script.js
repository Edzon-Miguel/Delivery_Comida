let paginaActual = 1;

const registrosPorPagina = 100;

async function crearPedido() {

    const pedido = {

        usuario: document.getElementById("usuario").value,

        restaurante: document.getElementById("restaurante").value,

        zona: document.getElementById("zona").value,

        monto: Number(document.getElementById("monto").value),

        cantidadProductos: Number(document.getElementById("cantidad").value)

    };

    try {

        const respuesta = await fetch(
            "https://localhost:7070/api/Pedidos",
            {
                method: "POST",
                headers:
                {
                    "Content-Type": "application/json"
                },
                body: JSON.stringify(pedido)
            });

        if (!respuesta.ok)
            throw new Error();

        alert("Pedido enviado correctamente");

        cargarDashboard();

        cargarHistorial();

    }
    catch {

        alert("Error al conectar con la API");

    }

}

function mostrarSeccion(seccion) {

    document.getElementById("pedido").style.display = "none";

    document.getElementById("dashboard").style.display = "none";

    document.getElementById("historial").style.display = "none";

    document.getElementById(seccion).style.display = "block";

    if (seccion == "dashboard")
        cargarDashboard();

    if (seccion == "historial")
        cargarHistorial();

}

let graficoZona;

let graficoMonto;

let graficoRestaurantes;

let graficoSaturacion;

async function cargarDashboard() {

    const respuesta = await fetch(
        "https://localhost:7070/api/Pedidos/dashboard");

    const datos = await respuesta.json();

    document.getElementById("totalPedidos").innerHTML =
        datos.TotalPedidos;

    document.getElementById("totalMonto").innerHTML =
        "L. " + datos.TotalMonto;

    document.getElementById("zonasActivas").innerHTML =
        datos.ZonasActivas;

    document.getElementById("totalRestaurantes").innerHTML =
        datos.TotalRestaurantes;

    document.getElementById("ultimaActualizacion").innerHTML =
        new Date().toLocaleTimeString();

    crearGraficos(datos);

}

function crearGraficos(datos) {

    if (graficoZona)
        graficoZona.destroy();

    if (graficoMonto)
        graficoMonto.destroy();

    if (graficoRestaurantes)
        graficoRestaurantes.destroy();

    if (graficoSaturacion)
        graficoSaturacion.destroy();


    // PEDIDOS POR ZONA

    graficoZona = new Chart(

        document.getElementById("graficoZona"),

        {

            type: "bar",

            data: {

                labels: datos.PedidosPorZona.map(x => x.zona),

                datasets: [

                    {

                        label: "Pedidos",

                        data: datos.PedidosPorZona.map(x => x.cantidad)

                    }

                ]

            }

        });


    // MONTO POR ZONA

    graficoMonto = new Chart(

        document.getElementById("graficoMonto"),

        {

            type: "bar",

            data: {

                labels: datos.MontoPorZona.map(x => x.zona),

                datasets: [

                    {

                        label: "Monto",

                        data: datos.MontoPorZona.map(x => x.monto)

                    }

                ]

            }

        });


    // TOP RESTAURANTES

    graficoRestaurantes = new Chart(

        document.getElementById("graficoRestaurantes"),

        {

            type: "bar",

            data: {

                labels: datos.TopRestaurantes.map(x => x.restaurante),

                datasets: [

                    {

                        label: "Pedidos",

                        data: datos.TopRestaurantes.map(x => x.cantidad)

                    }

                ]

            }

        });


    // SATURACION

    graficoSaturacion = new Chart(

        document.getElementById("graficoSaturacion"),

        {

            type: "bar",

            data: {

                labels: datos.SaturacionZona.map(x => x.zona),

                datasets: [

                    {

                        label: "% Saturación",

                        data: datos.SaturacionZona.map(x => x.porcentaje)

                    }

                ]

            }

        });

}

async function cargarHistorial()
{
    const respuesta = await fetch(
        `https://localhost:7070/api/Pedidos?pagina=${paginaActual}&cantidad=${registrosPorPagina}`);

    const resultado = await respuesta.json();

    const pedidos = resultado.datos;

    const total = resultado.total;

    const totalPaginas =
        Math.ceil(total / registrosPorPagina);

    const tbody =
        document.querySelector("#tablaPedidos tbody");

    tbody.innerHTML = "";

    pedidos.forEach(pedido =>
    {
        tbody.innerHTML += `
        <tr>
            <td>${pedido.usuario}</td>
            <td>${pedido.restaurante}</td>
            <td>${pedido.zona}</td>
            <td>L. ${pedido.monto}</td>
            <td>${pedido.cantidadProductos}</td>
            <td>${pedido.estado}</td>
            <td>${new Date(pedido.fecha).toLocaleString()}</td>
        </tr>`;
    });

    document.getElementById("paginaActual").innerHTML =
        `Página ${paginaActual} de ${totalPaginas} | Total registros: ${total}`;

    document.querySelector(".paginacion button:first-child").disabled =
        paginaActual == 1;

    document.querySelector(".paginacion button:last-child").disabled =
        paginaActual >= totalPaginas;
}

function paginaAnterior()
{
    if (paginaActual > 1)
    {
        paginaActual--;

        document.getElementById("paginaActual").innerHTML =
            "Página " + paginaActual;

        cargarHistorial();
    }
}

function paginaSiguiente()
{
    paginaActual++;

    document.getElementById("paginaActual").innerHTML =
        "Página " + paginaActual;

    cargarHistorial();
}

// ======================================
// GENERAR PEDIDOS MASIVOS
// ======================================

async function generarPedidosMasivos() {

    const boton = document.getElementById("btnMasivos");

    const estado = document.getElementById("estadoCarga");

    boton.disabled = true;

    boton.innerHTML = "Generando...";

    estado.innerHTML = "⏳ Generando 1000 pedidos...";

    const inicio = performance.now();

    try {

        const respuesta = await fetch(
            "https://localhost:7070/api/Pedidos/masivos/1000",
            {
                method: "POST"
            });

        if (!respuesta.ok)
            throw new Error();

        const resultado = await respuesta.json();

        const fin = performance.now();

        const tiempo = ((fin - inicio) / 1000).toFixed(2);

        estado.innerHTML =
            `✅ ${resultado.mensaje}<br><br>
             ⏱ Tiempo total: <strong>${tiempo} segundos</strong>`;

        cargarDashboard();

        paginaActual = 1;

        cargarHistorial();

    }
    catch {

        estado.innerHTML =
            "❌ Ocurrió un error al generar los pedidos.";

    }
    finally {

        boton.disabled = false;

        boton.innerHTML = "Generar 1000 Pedidos";

    }

}
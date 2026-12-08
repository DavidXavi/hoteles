Eres un ingeniero de sofware senior que respeta solid y arquitectura de software

usa y activa la libreria ponytail y codebasememory

Crea un guia del backend(en visual studio no code) y frontend en su archivo .md para hacerlo manualmente

Crea un sistema de hoteles en .net ultima version estable donde se guarde en /backend
y en el frontend con react en /frontend ultima version estable, los iconos deben ser de fontawesone y el font de monserrat de google con un url en el scss, color guinda de preferencia en los colores primarios.

El backend debe ser en base a C:\Users\User\source\repos\zenda-prod\api\zenda-backend pero mejorado, la idea es recordar lo que hice aca y aprender mas de .net, creacion de apis, pruebas owasp.

Considera que un rol administrador puede tener varios hoteles por administrar y debe tener los kpis y observar los movimientos de cada hotel y en tiempo real pero no saturando mucho el servidor

La base de datos de ser PostgreSQL considera que se puede cambiar a sql

cada modulo debe ser editable para cada rol, es decir al crear un rol se debe asignar un permiso si puede ver, crear, editar, eliminar, reestablecer y tambien debe ser administrable para cada rol.

Debe ser atuentificado por token y token refresh y guardar los token pero que no sea copiada por algun hacker, debe respetar owasp


este sistema debe tener notificaciones push con SignalR segun los roles, los roles deben ser:
    admin: acceso a todo
    vendedor:
    almacen:
    limpieza:
    superadmin: el de sistemas, supervisa a todas las empresas y sus hoteles. Solo lectura: KPI de ingresos y salidas de los usuarios en sus sesiones y KPI de los modulos importantes (ocupacion, ingresos, reservas web, limpieza). No opera ningun modulo ni ve datos de huespedes. Se crea en la base, no desde la API

el sistema debe tener un modulo de almacen de ingresos y salida donde cada habitacion pueda pedir varios productos y en algunos casos poder ser devueltos y registrarlos como venta y a futuro podria generar facturas, boletas y poder anularlas

hay clientes que todavia no van a emitir facturas ni boletas: para ellos el sistema emite notas de venta internas con la serie que elija cada cliente (RC01, TK01, NV01; 4 caracteres, sin empezar con F, B ni numero), con numeracion correlativa, que no se envian a SUNAT. El dia que pasen a facturar solo se les agregan las series F y B

el sistema debe poder tambien brindar servicios con precios o gratis y promociones en algunos casos, despues de que una habitacion es desocupada por un rol esta debe pasar a su limpieza o poder saltarse la limpieza y cuanto tiempo tomo la limpieza del personal

un usuario puede realizar la reserva de una habitacion desde la web con previo pago o pago ralizado y que sea idempotente

Crea una guia aparte para las tablas catalogo (CRUD simples: categorias, tipo de documento, tipo de movimiento del almacen y los demas que existan) en docs/GUIA_CATALOGOS.md, y un script en python (scripts/nuevo_catalogo.py) para crear mas rapido un CRUD simple nuevo

Crea una guia de pruebas unitarias y de integracion en docs/GUIA_PRUEBAS.md (xUnit, que probar en cada capa, como correrlas en Visual Studio y con dotnet test, y que las pruebas pasen antes de cada despliegue)

Las guias son para hacerlo manualmente y reforzar mis conocimientos de .NET para entrevistas: cada paso debe explicar el por que, y cada fase debe cerrar con preguntas de entrevista sobre lo que se hizo

Las guias deben ser didacticas: desde la instalacion de las herramientas y librerias (con el comando de instalacion, donde ejecutarlo y como comprobar que quedo instalado), la creacion de la solucion y los proyectos, y como referenciar las capas

Crea una guia para instalar los release en un servidor Windows (IIS) y otra para un servidor Linux con Docker en docs/GUIA_DESPLIEGUE.md

La estructura de carpetas que debe ir quedando (backend, pruebas, frontend, despliegue) esta en docs/GUIA_BACKEND.md, seccion Mapa; las pruebas van en proyectos aparte (Hoteles.UnitTests y Hoteles.IntegrationTests), no en una capa

El codigo debe compilar sin avisos con las reglas de calidad (Directory.Build.props y .editorconfig de GUIA_BACKEND, fase 1, paso 5) y pasar dotnet format; el producto sigue ISO/IEC 25010 y la evidencia del proceso ISO/IEC 29110 (seccion "Calidad de software" de GUIA_BACKEND)

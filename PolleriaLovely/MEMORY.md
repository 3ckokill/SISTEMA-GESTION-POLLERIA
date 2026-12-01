# Memoria de trabajo del proyecto

## Proyecto

- Sistema: sistema web de gestión para la pollería Lovely Chicken.
- Título general recomendado para el informe: "Diseño y desarrollo de un sistema web de gestión para la pollería Lovely Chicken".
- Repositorio local: `C:\Users\3ckok\Documents\SOL_PolleriaLovely\PolleriaLovely`.
- Rama revisada: `sprint1-seguridad`.
- Tecnología confirmada: C#, ASP.NET Core MVC, .NET 10, Entity Framework Core 10 y SQL Server.
- Patrón utilizado: Modelo Vista Controlador en una aplicación web monolítica con separación lógica entre modelos, vistas, controladores y acceso a datos.

## Fuentes de trabajo

1. Formato DIARS y documento de informe del proyecto.
2. Informe de Modelamiento y Análisis de Software, utilizado como fuente principal para antecedentes, problema, objetivos, requisitos, stakeholders, casos de uso y planificación.
3. Sílabo del curso Diseño y Arquitectura de Software, utilizado para organizar las 16 semanas, temas del curso y entregables.
4. Repositorio de la rama `sprint1-seguridad`, utilizado para verificar el estado real del software.
5. `AGENTS.md`, utilizado como instrucción permanente para respetar la arquitectura, la seguridad y el flujo de trabajo del proyecto.

## Avance del informe

### Capítulo II

- 2.1 Antecedentes teóricos: adaptados del informe de Modelamiento y relacionados con el proyecto de arquitectura.
- 2.2 Bases teóricas: se incluyeron Agile, ingeniería de software, orientación a objetos, UML, casos de uso, modelo entidad relación, C#, ASP.NET Core MVC, Entity Framework Core, SQL Server, autenticación, autorización y pruebas incrementales.
- 2.3 Análisis del problema: se desarrollaron identificación del problema, objetivos generales y específicos, y alcance de la solución.

### Capítulo IV

- 4.1 Alternativas de solución: se compararon procesos manuales, sistema comercial y sistema web propio.
- 4.2 Restricciones realistas: se consideraron restricciones económicas, de tiempo, tecnología, infraestructura, recursos humanos, seguridad, alcance, aspectos legales y operación.
- 4.3 Restricciones frente a alternativas: se analizó el efecto de las restricciones sobre cada alternativa.
- 4.4 Arquitecturas de software: se compararon arquitectura monolítica simple, MVC y microservicios. Se seleccionó una aplicación web monolítica organizada con MVC.
- 4.5 Validación de la solución: se propusieron métricas de productividad, rendimiento, usabilidad, seguridad y privacidad. Los valores obtenidos quedaron pendientes para la etapa de pruebas.
- 4.6 Cronograma y EDT: se organizaron 16 semanas según el sílabo. Se preparó un cronograma con estado hasta la semana 10 y una EDT visual adaptada al proyecto.

### Capítulo V

- 5.1 Modelado del negocio: el documento avanzado por el integrante incluye stakeholders, casos de uso del negocio y objetivos del negocio. Se revisó que los casos implementados se separen de los pendientes.
- 5.2 Requisitos del sistema: incluye requisitos funcionales, no funcionales, historias de usuario, criterios de aceptación, cuestionario y trazabilidad. Debe mantenerse la diferencia entre implementado, parcial y pendiente.
- 5.3 Visión de la solución: incluye propósito, problema, descripción del producto y alcance. Debe eliminarse cualquier texto de plantilla relacionado con sistemas de transporte y ajustar el alcance al estado real del repositorio.
- 5.4 Contexto del sistema: se preparó una redacción con interesados, usuarios, navegadores modernos, ASP.NET Core MVC, SQL Server, Entity Framework Core, entorno local y futuras condiciones de despliegue. No se debe mencionar Oracle 21c, Internet Explorer ni pasarelas de pago si no forman parte del proyecto.
- 5.5 Requerimientos de arquitectura: se redactaron el modelo general de casos de uso, la especificación resumida, la priorización, los atributos de calidad y las restricciones del sistema. Se diferenciaron los casos implementados (autenticación, cierre de sesión, productos y categorías) de los casos planificados (proveedores, insumos, pedidos, ventas, caja y reportes).
- El diagrama general compartido del informe de Modelamiento contiene entidades externas como SUNAT, SUNAFIL, MPC, INDECOPI, MINSA, entidades bancarias y otros actores que no forman parte del alcance confirmado del sistema actual. Puede conservarse como una representación amplia del contexto del negocio, pero no debe utilizarse como diagrama general de casos de uso del sistema DIARS sin aclaración o simplificación.
- Siguiente punto: 5.6 Diseño de arquitectura. El formato solicita: 5.6.1 diagrama de clases; 5.6.2 diagrama de interacción o secuencia; 5.6.3 diagrama de actividades; 5.6.4 diagrama de estados; 5.6.5 modelo de datos conceptual, lógico y físico; 5.6.6 diagrama de componentes; 5.6.7 diagrama de despliegue; 5.6.8 estilo arquitectónico aplicado; 5.6.9 patrones de diseño aplicados; 5.6.10 principios de diseño aplicados; y 5.6.11 justificación del diseño frente a atributos de calidad.
- La plantilla también indica que el estilo debe relacionarse con la elección del punto 4.4, que los patrones deben describirse con tipo, problema y aplicación, que los principios deben incluir evidencias y que la justificación debe relacionar cada atributo de calidad con una decisión de diseño.
- Para 5.6.1 se revisaron las clases reales del proyecto. El diagrama de clases debe incluir principalmente `Usuario`, `Rol`, `Categoria`, `Producto`, `Proveedor` e `Insumo`, con las relaciones Rol-Usuario, Categoria-Producto y Proveedor-Insumo. `BibliotecaDbContext`, los controladores y `LoginViewModel` se reservarán preferentemente para los diagramas de componentes o de secuencia, para no mezclar el modelo de dominio con la estructura técnica.
- El usuario solicitó además una versión completa del diagrama de clases para representar el diseño objetivo del sistema, aunque algunas clases todavía no estén implementadas. Esta versión debe identificarse en el informe como modelo propuesto o de alcance futuro. Incluirá usuarios/roles, clientes, mesas, pedidos, detalles de pedido, productos, categorías, insumos, proveedores, recetas, ventas, detalles de venta, caja y comprobantes, manteniendo relaciones entre todos los módulos.
- Para 5.6.2 se definió un diagrama de secuencia propuesto del flujo completo: el Cliente solicita un pedido, el Mozo lo registra mediante la interfaz MVC, el sistema valida los productos y guarda el pedido, el área de atención/cocina actualiza su estado, el Cajero registra el pago, se actualiza la Caja y se emite el ComprobantePago.
- El documento `2026-2_ISC-Informe_Proyecto Final_DIARS - AVANCE.docx` compartido por el usuario ya contiene avance de los puntos 5.6.3 Diagrama de actividades y 5.6.4 Diagrama de estados. El siguiente apartado a trabajar es 5.6.5 Modelo de datos.
- Para 5.6.5 el formato solicita el modelo conceptual, lógico y físico. Se elaborará un modelo de datos objetivo completo, conectado con el diagrama de clases propuesto, incluyendo usuarios/roles, clientes, mesas, categorías, productos, proveedores, insumos, recetas, pedidos, detalles de pedido, ventas, detalles de venta, caja y comprobantes. Se indicará que las entidades todavía no implementadas corresponden al diseño futuro.
- El usuario decidió diferenciar los modelos: el modelo lógico se presentará mediante entidades, atributos, claves primarias, claves foráneas y relaciones, sin tipos de datos SQL; el modelo físico será la versión detallada previamente elaborada con tipos como `INT`, `NVARCHAR`, `DECIMAL` y `DATETIME2`.
- Para la explicación del punto 5.6.5 se colocarán dos representaciones: el modelo físico completo como meta o visión final del sistema, y el modelo actual obtenido de SQL Server como evidencia del estado implementado. Si el segundo diagrama proviene directamente de SQL Server, se aclarará que técnicamente representa la base de datos física actual, aunque se utilice para mostrar el avance real frente al modelo propuesto.
- Para 5.6.6 se elaborará un diagrama de componentes basado en la aplicación monolítica ASP.NET Core MVC. Incluirá navegador, vistas Razor, controladores, servicios de aplicación propuestos, modelos de dominio, `BibliotecaDbContext`, Entity Framework Core, autenticación/autorización y SQL Server. Los componentes actuales y los propuestos se diferenciarán mediante estereotipos y una nota explicativa.
- El primer diagrama de componentes resultó visualmente saturado por muchas conexiones y etiquetas extensas. Se decidió utilizar una versión agrupada por responsabilidad, con etiquetas cortas y mayor separación, para mejorar la legibilidad sin perder la relación entre presentación, MVC, servicios, dominio, acceso a datos y SQL Server.
- Para 5.6.7 se elaborará un diagrama de despliegue realista: equipos de Administrador, Cajero y Mozo con navegador web; servidor de aplicación con ASP.NET Core MVC; y servidor de base de datos con SQL Server. Se indicará que inicialmente puede ejecutarse en un entorno local o red interna, y que la separación física de servidores es la proyección del despliegue futuro.
- Para 5.6.8 se confirmó la indicación exacta del formato: declarar el estilo elegido en 4.4 y explicar cómo se materializa mediante un párrafo y una referencia. Se utilizará la arquitectura web MVC dentro de una aplicación monolítica, relacionándola con los modelos, vistas Razor, controladores, `BibliotecaDbContext`, Entity Framework Core, SQL Server y la autenticación/autorización. La capa de servicios del diagrama de componentes se presentará como organización propuesta, no como implementación actual.
- Para 5.6.9 la plantilla solicita una tabla con: patrón, tipo (diseño o arquitectónico), problema que resuelve y dónde se aplica. Se utilizarán MVC, inyección de dependencias y Data Mapper/ORM mediante Entity Framework Core como patrones observables, y Service Layer únicamente como patrón propuesto para futuras iteraciones.
- Para 5.6.10 la plantilla solicita: principio de diseño, cómo se aplica y evidencias mediante diagramas o clases. Se desarrollarán separación de responsabilidades, bajo acoplamiento, alta cohesión, principio de responsabilidad única y reutilización, diferenciando las evidencias actuales de las propuestas.
- El usuario decidió pasar directamente al punto 5.7.2 porque los prototipos del punto 5.7.1 ya fueron avanzados en el documento compartido. El punto 5.6.11 queda pendiente para retomarlo posteriormente.
- Para 5.7.2 la plantilla solicita proponer y documentar pruebas de funcionalidad, aceptación y usabilidad, indicando objetivo, datos de entrada, resultado esperado, resultado obtenido, estado (aprobado/fallido) y evidencias. Las pruebas de categorías y parte de productos cuentan con validación manual del usuario; las demás deben presentarse como pendientes o planificadas si aún no se ejecutaron.
- Se rotuló el documento final `2026-2_ISC-Informe_Proyecto Final_DIARS.docx`: se agregaron títulos numerados a 32 tablas y 23 figuras técnicas, diagramas y capturas de prototipos. Se excluyeron imágenes decorativas de la portada y se conservó un respaldo antes de los cambios.
- Se reemplazó el documento original `C:\Users\3ckok\Documents\2026-2_ISC-Informe_Proyecto Final_DIARS.docx` por la versión corregida. Se asignaron estilos `Heading 1`, `Heading 2` y `Heading 3` a la estructura del informe, incluyendo Metodología Ágile, Ventajas y Desventajas. La versión final contiene 10 títulos principales, 61 subtítulos y 89 subsubtítulos, conserva 32 tablas y 23 figuras, y tiene activada la actualización automática del índice. Se mantuvo el respaldo anterior a los cambios.
- Se agregaron al documento original los campos automáticos de **Índice de tablas** y **Índice de figuras**, usando las etiquetas de los 32 cuadros y 23 figuras ya rotulados. Se dejó también activada la actualización automática de estos índices y se creó el respaldo `2026-2_ISC-Informe_Proyecto Final_DIARS_respaldo_antes_indices.docx`.
- Se corrigió el problema de índices vacíos: los rótulos de 27 tablas y 23 figuras fueron convertidos mediante edición interna del DOCX en campos `SEQ Tabla` y `SEQ Figura`, que Word reconoce para los índices de ilustraciones. Se preservaron los campos internos de Zotero presentes en el documento y se validaron los campos `TOC` para Tabla y Figura. Se creó el respaldo `2026-2_ISC-Informe_Proyecto Final_DIARS_respaldo_antes_vinculos.docx`.
- Se completó `T2_Informe_Medicion_DIARS.docx` con las páginas de evidencia tomadas del índice general del informe DIARS: 2.3.3 (15), 4.2 (20), 4.3 (22), 5.1 (31), 5.2 (34 y matriz en 36), 5.3 (37), 5.4 (39) y 5.7.1 (58). Se creó el respaldo `T2_Informe_Medicion_DIARS_respaldo.docx`.

## Estado real del software verificado

- Autenticación mediante cookies.
- Contraseñas procesadas con `IPasswordHasher<Usuario>`.
- Roles Administrador, Cajero y Mozo.
- Autorización por rol en controladores.
- CRUD de categorías.
- CRUD de productos.
- Validaciones de productos y categorías.
- Entity Framework Core y SQL Server configurados.
- Migraciones existentes en el proyecto.
- Módulos de pedidos por mesa, ventas, caja, delivery, reportes completos, proveedores e insumos con interfaz CRUD: pendientes o no confirmados como implementados en la rama revisada.

## Método de trabajo acordado

1. Revisar primero las indicaciones exactas del formato DIARS.
2. Consultar el informe de Modelamiento para reutilizar información pertinente.
3. Revisar el sílabo cuando el apartado requiera cronograma, temas o entregables del curso.
4. Consultar el repositorio y la rama `sprint1-seguridad` para comprobar el estado real del software.
5. Diferenciar siempre entre implementado, parcial, pendiente, diseñado y planificado.
6. Redactar con un nivel apropiado para estudiantes universitarios, evitando exagerar el alcance o presentar una solución más profesional de la que realmente corresponde.
7. Avanzar punto por punto y entregar primero una versión sencilla que pueda mejorarse después.
8. Preguntar al usuario cuando falte un dato que pueda cambiar la redacción o el alcance.
9. No modificar código cuando el usuario solicite únicamente análisis o redacción.
10. No editar el DOCX sin autorización expresa. Si se edita, conservar una copia de respaldo y verificar que no se elimine contenido previo.
11. Al final de cada respuesta, incluir un resumen breve del avance y señalar el siguiente punto de trabajo.
12. Para los diagramas, diferenciar entre contexto general del negocio, arquitectura propuesta y funcionalidades realmente incluidas en el alcance del sistema. No incorporar actores o integraciones externas solamente para hacer que el diagrama parezca más completo.

## Reglas de redacción del informe

- No presentar como implementada una funcionalidad que solo está planificada.
- No confundir el cronograma académico con el porcentaje real de implementación.
- Utilizar una codificación consistente para objetivos, requisitos y casos de uso.
- Mantener coherencia entre requisitos, casos de uso, arquitectura, componentes y pruebas.
- Cuando se propongan métricas, distinguir valor objetivo de valor obtenido.
- Las funcionalidades futuras pueden describirse como alcance previsto o siguientes iteraciones.

## Próximo trabajo

Desarrollar el punto 5.6 del formato DIARS:

- Revisar las indicaciones exactas del formato para identificar los subapartados y diagramas solicitados.
- Definir la arquitectura actual: aplicación web monolítica ASP.NET Core MVC, con separación lógica entre modelos, vistas, controladores y acceso a datos.
- Elaborar los diagramas solicitados por la plantilla: clases, secuencia, actividades, estados, modelo de datos, componentes y despliegue.
- Redactar el estilo arquitectónico, patrones, principios y justificación frente a los atributos de calidad.
- Representar por separado los módulos implementados y los módulos previstos para futuras iteraciones.

Antes de redactar cada subpunto se debe revisar el formato DIARS, los requisitos del informe de Modelamiento y el estado real de la rama `sprint1-seguridad`.


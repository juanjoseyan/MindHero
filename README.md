# MindHero

MindHero es una aplicación cognitiva gamificada creada por el Equipo 3 para la asignatura **Herramientas de Programación II**. El proyecto ayuda a los usuarios a mejorar memoria y atención mediante retos diarios, seguimiento de progreso y recompensas.

## Integrantes y roles
- **Joan Jose Yances** – Lidera la lógica de negocio y el diseño de la base de datos.
- **Juan Fernando Espinosa** – Responsable del front-end (Windows Forms) y la experiencia de usuario.

## Ejecución del proyecto
1. Clonar el repositorio: `git clone <url>`
2. Abrir la solución de Windows Forms (carpeta `src/` una vez creada) con Visual Studio 2022 o superior.
3. Restaurar paquetes NuGet y ejecutar el proyecto para ver los formularios iniciales.
4. Importar el script de base de datos `sql/Script_Inicial.sql` en SQL Server para preparar datos semilla.

## Enlace al script SQL
El script inicial se encuentra en `sql/Script_Inicial.sql`.

## Objetivo del proyecto final
Entregar dos hitos:
- **Parte 1 (6 de noviembre):** Análisis, reglas de negocio, prototipos de interfaz, modelo de base de datos y demostración del patrón Factory.
- **Parte 2 (25 de noviembre):** Conexión real a base de datos con Singleton, repositorios por entidad y flujo completo UI-Lógica-BD.

## Tecnología
- Lenguaje: C# (.NET 8)
- Base de datos objetivo: SQL Server
- Patrones: Factory (parte 1), Singleton y Repository (parte 2)

## Estructura actual
- `docs/`: Documentación de entregables.
- `sql/`: Scripts de base de datos.
- `src/`: Código C# (capas de dominio y formularios).

## Ejecución paso a paso (versión inicial)
1. Revisar `docs/Entregable1.md` para entender reglas de negocio, flujos y diseño.
2. Ejecutar los formularios base desde Visual Studio para navegar entre Login, Panel y Reto.
3. Usar los datos semilla definidos en el script SQL para simular información si aún no se conecta la BD.

## Capturas y validaciones
Las capturas de la aplicación se agregarán conforme avancen los formularios. Los mensajes de retroalimentación (MessageBox) para validaciones básicas están considerados en la guía de `Entregable1.md`.


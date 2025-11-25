# Entregable Parte 1 – MindHero (6 de noviembre)

Este documento resume el análisis, las reglas de negocio, la interfaz inicial, el modelo de base de datos y la demostración del patrón Factory para MindHero.

## 1. Descripción y reglas de negocio
### 1.1 Breve descripción
MindHero es un juego cognitivo que propone retos diarios de memoria y atención. El propósito es ayudar a estudiantes y profesionales a mejorar su rendimiento cognitivo con sesiones breves, puntuaciones, recompensas y seguimiento de progreso.

### 1.2 Usuarios
- **Jugador:** realiza retos diarios y visualiza su progreso.
- **Coach/Administrador:** configura retos y revisa estadísticas agregadas.

### 1.3 Reglas de negocio (10)
1. Un usuario debe completar al menos **un reto diario** para mantener la racha activa.
2. Si un usuario falla dos veces consecutivas un reto, se muestra una **recomendación personalizada** antes de continuar.
3. Las rachas se pierden si pasan más de **48 horas** sin completar un reto.
4. Cada reto otorga **XP** proporcional a la dificultad (fácil: 10, medio: 20, difícil: 40).
5. Las recompensas se desbloquean al acumular **100 XP** y luego cada múltiplo de 250 XP.
6. Un usuario no puede iniciar un reto nuevo si ya tiene uno **en progreso** y sin finalizar.
7. Los intentos de un reto están limitados a **3**; al agotarse, el reto se marca como fallido.
8. Las estadísticas semanales se calculan sobre los últimos **7 días** registrados.
9. Solo los administradores pueden **crear o archivar** tipos de reto.
10. Cada sesión de entrenamiento dura máximo **20 minutos** para evitar fatiga.

### 1.4 Funcionalidades (2)
- **Gestión de retos diarios:** asignar y resolver retos según el nivel del usuario, con validaciones de intentos y cálculo de XP.
- **Seguimiento de progreso:** mostrar rachas, XP acumulado y recompensas desbloqueadas con retroalimentación visual y mensajes.

## 2. Interfaz de usuario (Windows Forms)
Tres formularios iniciales con navegación funcional planificada:
1. **FrmLogin**: valida campos de correo y contraseña (no vacíos, formato de correo). Al iniciar sesión, muestra un `MessageBox` de éxito o error simulado y navega a `FrmDashboard`.
2. **FrmDashboard**: presenta estadísticas rápidas (racha, XP) y botones "Empezar reto" y "Historial". El botón de reto abre `FrmReto`; el de historial mostrará una lista básica (mock) con `ListBox`.
3. **FrmReto**: permite iniciar un reto de memoria o atención. Valida selección de tipo de reto y nivel; si faltan datos muestra `MessageBox` con error. Incluye botón para registrar resultado (éxito/fallo) que actualiza XP simulado.

**Validaciones básicas**
- Campos vacíos en login y selección de reto muestran `MessageBox.Show` con mensajes de error.
- Se valida formato de correo usando `System.Text.RegularExpressions`.
- Los datos simulados se almacenan en listas en memoria mientras se conecta la BD.

## 3. Modelo de base de datos
### 3.1 Tablas (3FN)
- **Usuarios** (PK: UsuarioId) – almacena credenciales y rol.
- **Retos** (PK: RetoId, FK: TipoRetoId) – catálogo de retos configurables.
- **TiposReto** (PK: TipoRetoId) – define categorías (Memoria, Atención, etc.).
- **Sesiones** (PK: SesionId, FK: UsuarioId, FK: RetoId) – registros de ejecución con XP, estado y duración.

### 3.2 DER (descripción)
`Usuarios 1..n —< Sesiones >— n..1 Retos` y `TiposReto 1..n —< Retos`. Las claves foráneas garantizan integridad y normalización.

### 3.3 Script SQL
El script `sql/Script_Inicial.sql` incluye `CREATE TABLE`, llaves primarias/foráneas y datos semilla (usuarios, tipos de reto y retos).

## 4. Implementación del patrón Factory
### 4.1 Clases
- **RetoCognitivo (abstracta):** define propiedades comunes (Nombre, Dificultad, XPBase) y método `CalcularXP(int intentosRestantes)`.
- **RetoMemoria** y **RetoAtencion**: clases derivadas que implementan lógica específica de XP.
- **IRetoFactory**: interfaz con método `CrearReto(TipoReto tipo, string dificultad)`.
- **RetoFactory**: clase concreta que aplica `switch` por enumeración `TipoReto` y devuelve la instancia adecuada.

### 4.2 Uso desde la interfaz
- `FrmReto` invoca a `RetoFactory` para crear el reto seleccionado y calcular el XP mostrado en pantalla.
- La lógica usa listas simuladas para registrar resultados mientras se integra la BD.

### 4.3 Fragmento de código
```csharp
var factory = new RetoFactory();
var reto = factory.CrearReto(TipoReto.Memoria, "Medio");
var xpGanado = reto.CalcularXP(intentosRestantes: 2);
MessageBox.Show($"XP obtenido: {xpGanado}");
```

## 5. Uso de Git
- Repositorio inicializado en GitHub con historial de commits.
- README con descripción, roles, instrucciones y ruta del script SQL.

## Próximos pasos (Parte 2)
- Implementar Singleton para `DbConnection` y repositorios por entidad.
- Conectar formularios a la capa de datos real y cubrir los tres casos de prueba (mínimo, típico, máximo).
- Documentar capturas y actualizar el README final.

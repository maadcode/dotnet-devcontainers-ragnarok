---
applyTo: "**/*.feature"
---

# Estándar Gherkin del Proyecto

## 1. Estructura de Archivo
Todo archivo de requisitos o pruebas de comportamiento debe seguir la estructura:
- **Característica**: Título claro del valor de negocio.
- **Contexto** (Opcional): Precondiciones que aplican a todos los escenarios.
- **Escenario**: Descripción del caso de prueba.
- **Regla de Tres (Given-When-Then)**:
  - **Dado**: El estado inicial o precondición.
  - **Cuando**: La acción clave realizada por el usuario o sistema.
  - **Entonces**: El resultado observable y verificable.

## 2. Reglas de Redacción
- **Idioma**: Español (Neutro/Técnico).
- **Abstracción**: Enfoque en el "Qué" (negocio), no en el "Cómo" (UI/Técnico). 
  - *Mal*: "Cuando hago clic en el botón azul de enviar".
  - *Bien*: "Cuando envío la solicitud de registro".
- **Scenario Outlines**: Obligatorio para pruebas con múltiples juegos de datos. Usar siempre la tabla `Ejemplos`.
- **Background**: No usar para inicializar bases de datos, sino para estados lógicos del negocio.

## 3. Palabras Clave Permitidas
- `Característica`, `Escenario`, `Esquema del escenario`, `Ejemplos`, `Contexto`.
- `Dado`, `Cuando`, `Entonces`, `Y`, `Pero`.

## 4. Ejemplo de Referencia
```gherkin
Característica: Gestión de Personajes
  Como usuario administrador
  Quiero registrar nuevos personajes
  Para mantener actualizado el roster del juego

  Contexto:
    Dado que el usuario tiene permisos de "Admin"
    Y la base de datos de personajes está operativa

  Escenario: Registro exitoso de un Humano
    Dado que ingreso un nombre válido "Aragorn"
    Y selecciono la facción "Humano"
    Cuando confirmo el registro
    Entonces el sistema debe retornar el código 201
    Y el personaje debe aparecer en la lista global

  Esquema del escenario: Validación de niveles de poder
    Dado que ingreso un personaje con nivel <nivel>
    Cuando intento guardar el registro
    Entonces el resultado debe ser <resultado>

    Ejemplos:
      | nivel | resultado |
      | 85    | "Éxito"   |
      | 100   | "Éxito"   |
      | 84    | "Error"   |
      | 101   | "Error"   |
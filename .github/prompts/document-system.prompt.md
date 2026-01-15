---
description: 'Plantillas para documentación técnica, funcional y arquitectónica del sistema.'
---

# Plantillas de Documentación de Arquitectura

## 1. Vista Funcional
- **Objetivo**: Propósito del módulo o funcionalidad.
- **Flujo de Negocio**: Diagrama `flowchart TD` de Mermaid.
- **Reglas de Negocio**: Restricciones funcionales (ej. PowerLevel 85-100).

## 2. Vista Técnica
- **Arquitectura de Software**: Diagramas C4 (Context y Container).
- **Diseño de Datos**: Diagrama `erDiagram` de Mermaid reflejando la configuración de Fluent API.
- **Interacciones**: Diagramas de secuencia para flujos entre API, Servicios y Base de Datos.
- **Contrato de API**: Resumen de endpoints, nombres PascalCase y tags obligatorios.

## Directrices de Estilo
- **Sin Emojis**: Mantener tono estrictamente profesional.
- **Visual Primero**: Los diagramas deben preceder a cualquier bloque de texto.
- **Tablas**: Usar para descripciones de campos, variables de entorno y códigos HTTP.
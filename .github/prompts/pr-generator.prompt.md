---
description: 'Genera la descripción de un Pull Request técnico vinculándolo con Jira.'
---

# PR Template Generator

## Título
`[Tipo]: Breve descripción` (Tipos: feat, fix, refactor, chore)

## Contenido
### Descripcion
- **Cambios realizados**: [Resumen técnico de la implementación]
- **ID de Ticket**: [Vincular ticket de Jira]
- **Módulos**: [Lista de componentes modificados]

### Checklist de Calidad
- [ ] Nomenclatura de tests cumple el estándar [Metodo]_[Comportamiento]_[Resultado].
- [ ] Implementación sigue el patrón AAA.
- [ ] Cobertura validada mediante ejecución en terminal.
- [ ] Ausencia de comentarios innecesarios en el código.

### Resultados
[Insertar resumen del output de dotnet test]
# Matrices GQM del TP5

[Informe técnico, sección Matrices GQM](https://docs.google.com/document/d/1FOapfhdj1olXcjkUrkxZ3uRoCfU_5phMK2Qd3s3KZ1s/edit?tab=t.0#heading=h.avuxm6t6mqkw) · [Tarjeta MET-05](https://trello.com/c/TOXXG3vq/77-tp5met-05-formular-las-matrices-gqm)

Las tres matrices definen qué medimos, con qué evidencia y cómo interpretamos los resultados del sistema de e-commerce. Se basan en la [consigna del TP5](https://drive.google.com/file/d/1gFG9VQnzO96K9jPUufWBZU4TjeCXesxN/view), la [guía de la cátedra](https://drive.google.com/file/d/1TeFbKvXux5yeU0QAGidB41v4jl1iLITr/view) y los criterios de [MET-05](https://trello.com/c/TOXXG3vq/77-tp5met-05-formular-las-matrices-gqm).

La calidad de producto se evalúa sobre la [solución backend .NET 8](https://github.com/agustinvallante/ICS2026-backend/blob/development/Dsw2025Tpi.sln). [El cliente React consume esa API](https://github.com/agustinvallante/ICS2026-frontend/blob/development/src/modules/shared/api/axiosInstance.js) y ayuda a identificar flujos de uso críticos. El eje de proceso abarca las tarjetas del equipo de los Sprints 1 a 3, incluidas las del frontend que correspondan al período. El eje de entrega toma los despliegues del backend en Azure.

## Eje 1. Calidad de producto

**Meta.** Evaluar la mantenibilidad y la testeabilidad del código productivo de la API .NET desde la perspectiva del equipo de desarrollo y calidad, para decidir qué componentes priorizar en las pruebas y la refactorización.

| Pregunta | Métrica, tipo y fuente | Umbral de evaluación |
| --- | --- | --- |
| ¿Qué métodos o controladores concentran mayor complejidad? | Complejidad ciclomática de McCabe y cognitiva (derivadas). SonarCloud y, si hace falta, analizador local sobre el mismo SHA. Ordenar por McCabe y usar la cognitiva para resolver empates y comparar el top 5. | CC ≤ 10 por método. Valor cognitivo de los cinco casos para diagnóstico. |
| ¿Dónde se concentra el esfuerzo de remediación? | Deuda SQALE en horas o días y porcentaje de líneas duplicadas (derivadas). Recuento de code smells por severidad, con foco en bloqueantes, críticos y mayores (directa). Fuente: SonarCloud. | Duplicación ≤ 5 %. Priorizar hallazgos por severidad y esfuerzo de remediación. |
| ¿Qué cobertura tienen los servicios críticos? | Cobertura compuesta, de líneas y de condiciones (derivadas). SonarCloud con los dos informes OpenCover de Coverlet del mismo commit. | Cobertura compuesta ≥ 70 % en servicios críticos. |

Se consideran críticos [OrdersManagementService](https://github.com/agustinvallante/ICS2026-backend/blob/development/Dsw2025Tpi.Application/Services/OrdersManagementService.cs), por el checkout, la creación de órdenes y la actualización de stock, y [ProductsManagementService](https://github.com/agustinvallante/ICS2026-backend/blob/development/Dsw2025Tpi.Application/Services/ProductsManagementService.cs), por las reglas del catálogo. La cobertura objetivo es la compuesta de SonarCloud, desglosada en líneas y condiciones. La comparación se hace sobre el mismo commit con los [OpenCover unitario y de integración](https://github.com/agustinvallante/ICS2026-backend/actions/runs/48456583316).

**Correspondencia ISO/IEC.** Analizabilidad y testeabilidad de ISO/IEC 9126 se mantienen en [ISO/IEC 25010:2011](https://www.iso.org/obp/ui/?_escaped_fragment_=iso%3Astd%3Aiso-iec%3A25010%3Aed-1%3Av1%3Aen). En el modelo de 2011, la modificabilidad reúne cambiabilidad y estabilidad, y se incorporan modularidad y reutilización. La guía de cátedra también vincula estabilidad con modularidad para interpretar el impacto de cambios. En este TP, la complejidad cognitiva informa la analizabilidad y la ciclomática y la cobertura orientan el análisis de la testeabilidad.

## Eje 2. Calidad de proceso y proyecto

**Meta.** Evaluar la previsibilidad y las demoras del flujo de trabajo del equipo en Trello durante los Sprints 1 a 3, desde la perspectiva del equipo Scrum, para localizar desvíos de planificación y cuellos de botella en revisión y QA.

| Pregunta | Métrica, tipo y fuente | Umbral de evaluación |
| --- | --- | --- |
| ¿Cuánto de lo planificado se completa por sprint? | SP y estados de Trello (directas). Velocidad = suma de SP en Done con DoD. Cumplimiento = SP terminados ÷ SP comprometidos × 100. Variación = \|velocidad actual − previa\| ÷ previa × 100 (derivadas). | Variación < 15 % entre sprints. Referencia de cumplimiento: 100 % del compromiso. |
| ¿Cuánto demora una tarjeta desde el Backlog hasta Done? | Fecha de creación y llegada a Done (directas). Lead Time = Done − creación. Calcular promedio y mediana por sprint (derivadas). Actividad y export de Trello. | Propuesta para revisión: mediana ≤ duración del sprint. Usar el promedio para detectar demoras largas. |
| ¿Qué parte del ciclo se dedica a revisión y QA? | Entradas y salidas de Trello (directas). Tiempos en Review y QA y ratio = (salida de QA − entrada a Review) ÷ tiempo de In Progress a Done × 100 (derivadas). | Ratio Review + QA ≤ 40 % del ciclo. |

Para reconstruir los tiempos se conservan el ID de tarjeta, los SP, las fechas y las transiciones de actividad. El tiempo de verificación abarca desde la entrada a In Code Review hasta la salida de In QA según la guía. Si faltan transiciones, se registra el caso excluido y la cantidad de tarjetas válidas por cálculo. El Lead Time de Trello comienza en el Backlog.

## Eje 3. Rendimiento de entrega DevOps

**Meta.** Evaluar el ritmo de publicación y la recuperación del pipeline del backend en Azure, desde la perspectiva del equipo que desarrolla y opera la API, para identificar demoras entre commit y despliegue y observar la respuesta ante un fallo de CI/CD.

| Pregunta | Métrica, tipo y fuente | Umbral de evaluación |
| --- | --- | --- |
| ¿Con qué frecuencia publicamos en Azure? | Deployment Frequency = despliegues exitosos en main ÷ semanas observadas (derivada). Recuento de jobs exitosos y fecha de fin (directas). GitHub Actions. | Elite: varios al día. High: entre uno al mes y uno por semana. Medium/Low: menos de uno al mes. |
| ¿Cuánto tarda un cambio desde su primer commit hasta su entrega? | Change Lead Time = primer despliegue exitoso que incluye el PR − primer commit del PR. Reportar la mediana (derivadas). Fechas del PR, commit y job de GitHub (directas). | Elite: < 1 h. High: de 1 día a 1 semana. Medium/Low: > 1 mes. |
| ¿Cuánto demora el pipeline en volver a verde tras un fallo? | MTTR = fin del run verde correctivo − fin del run rojo (derivada). Estado, fecha, run y SHA del par (directas). GitHub Actions. | Elite: < 1 h. High: < 1 día. Medium/Low: > 1 semana. |

La fuente es el [workflow deploy-main.yml](https://github.com/agustinvallante/ICS2026-backend/blob/main/.github/workflows/deploy-main.yml). El despliegue se acredita con el job build-and-deploy exitoso en main. Para el MTTR se registra el fallo y el verde de un commit correctivo distinto. Un ejercicio controlado se documenta como recuperación del pipeline. Los niveles siguen la guía del TP5. En umbrales superpuestos se usa el nivel más exigente, y los tramos que la guía deja sin clasificación se consignan como tales.

Aplicación en el [Sprint 4](https://trello.com/c/SHnniwl0/80-tp5plan-sprint-4). [MET-01](https://trello.com/c/leKj04rt) instrumenta el backend en paralelo con MET-05. Con la revisión de estas matrices, [MET-02](https://trello.com/c/NN7MwNmC) releva calidad de producto, [MET-03](https://trello.com/c/GoBHzkIN) analiza Trello y [MET-04](https://trello.com/c/g2z96rfU) mide la entrega. [MET-06](https://trello.com/c/1GGdgNNh) usa los hallazgos de producto y los criterios GQM para formular el PDCA. [DOC-01](https://trello.com/c/HNPr0NSb) integra resultados de los tres ejes.

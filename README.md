FitZona - Formulario de inscripción

Estudiante: Giamcarlo Asencio Robles
Matrícula: 2025-3103
Asignatura: Programación Básica
Profesor: Gamalier Reyes del Carmen

* Descripción del programa

Aplicación de escritorio hecha en "C# con Windows Forms" para el gimnasio FitZona. Reemplaza el registro en papel de las inscripciones: captura los datos del cliente, su plan, los servicios adicionales y la forma de pago, y calcula el total mensual a pagar.


* Datos de entrada, proceso y salida

* Entrada
- Nombre completo y teléfono del cliente.
- Edad (NumericUpDown, mínimo 14 y máximo 80).
- Plan: Básico (RD$ 1,200), Estándar (RD$ 1,800) o Premium (RD$ 2,500).
- Servicios adicionales: Entrenador personal (RD$ 1,000), Casillero (RD$ 300), Clases de spinning (RD$ 500).
- Forma de pago: Efectivo (5 % de descuento), Tarjeta (3 % de recargo) o Transferencia (sin cambio).

* Proceso
1. Se valida que el nombre y el teléfono no estén vacíos y que haya un plan y una forma de pago seleccionados.
2. `subtotal = plan + servicios adicionales`
3. Según la forma de pago se calcula el descuento (efectivo) o el recargo (tarjeta).
4. `total = subtotal - descuento + recargo`

* Salida
Se muestran subtotal, descuento, recargo y total a pagar, todos con dos decimales (ejemplo: Estándar + casillero + spinning pagado en efectivo = subtotal RD$ 2,600.00, descuento RD$ 130.00, total RD$ 2,470.00).

* Comportamiento del formulario
- `grpServicios` está deshabilitado hasta que se elige un plan.
- `pnlResumen` está oculto hasta que se realiza un cálculo válido.
- `btnLimpiar` devuelve el formulario a su estado inicial.
- `btnSalir` pide confirmación con un `MessageBox` antes de cerrar.



* Capturas

* Estado inicial
<img width="960" height="961" alt="Captura de pantalla 2026-12-03 182209" src="https://github.com/user-attachments/assets/41d2ee02-855c-4c40-b706-161169f4185f" />


* Con un cálculo realizado
<img width="957" height="961" alt="Captura de pantalla 2026-12-03 180455" src="https://github.com/user-attachments/assets/90fc7632-21ce-4d8b-b73b-bf47fbf658b2" />


* Con un mensaje de validación
<img width="959" height="960" alt="Captura de pantalla 2026-12-03 184428" src="https://github.com/user-attachments/assets/f2a2a0db-1da6-46f2-85a1-e7f80971c5e8" />


# Control de Inventario — Almacén "La Económica"

- **Estudiante:** Ronald Valdez Francisco
- **Matrícula:** 2025-1402
- **Asignatura:** Programación Básica
- **Profesor:** Gamalier Reyes del Carmen

## Descripción del programa

Aplicación de escritorio desarrollada en C# con Windows Forms (`frmInventario`) para controlar las entradas y salidas de un producto en el almacén "La Economica" y determinar cuando debe reponerse. Usa `ErrorProvider` para validar los campos y `MessageBox` para mostrar  alertas y confirmaciones.

## Datos de entrada, proceso y salida

### Datos de entrada

- **Datos del producto:** Codigo de 3 digitos (`txtCodigo`), nombre del producto (`txtProducto`), costo unitario decimal mayor que 0 (`txtCosto`), existencia entera de 0 en adelante (`txtExistencia`) y stock minimo entero mayor que 0 (`txtMinimo`).
- **Movimiento de inventario:** Tipo de movimiento mediante `rbtEntrada` o `rbtSalida` y cantidad entera mayor que 0 (`txtMovimiento`).

### Proceso

1. **Registrar:** Validar los campos de entrada con `ErrorProvider`, guardar los datos del producto en variables, calcular y mostrar el valor del inventario (`existencia * costo`) y bloquear los campos de registro.
2. **Aplicar:** Verificar que exista un producto registrado y que el movimiento sea valido; si es salida, comprobar que no supere la existencia actual y pedir confirmacion (`Sí/No`). Sumar o restar el movimiento a la existencia y actualizar el valor del inventario.
3. **Regla de reposicion:** Mostrar que el producto debe reponerse cuando la existencia sea menor o igual al minimo (`existencia <= minimo`).
4. **Nuevo producto / Salir:** Limpiar y desbloquear los campos para un nuevo registro, o confirmar antes de cerrar la aplicación.

### Salida

- **Resumen en pantalla:** Valor del inventario (`existencia * costo`) y existencia actual del producto.
- **Alertas (`MessageBox`):**
  - **Warning:** Aplicar movimiento sin producto registrado o producto por reponer.
  - **Question (Sí/No):** Confirmar salida del producto y confirmar salida de la aplicación.
  - **Information:** Producto registrado o movimiento aplicado.

## Capturas de pantalla

### 1. Estado inicial del formulario
<img width="687" height="430" alt="image" src="https://github.com/user-attachments/assets/4c869bc4-4c14-4a0b-829f-4da87d75b78e" />


### 2. Producto registrado y movimiento aplicado

<img width="697" height="425" alt="image" src="https://github.com/user-attachments/assets/37e723ad-3e21-4a14-a886-1b3e092ccb55" />

### 3. Validacion con ErrorProvider y alertas
<img width="987" height="405" alt="image" src="https://github.com/user-attachments/assets/3e29bb0a-84aa-422a-9358-c16bfd4c200b" />

----------------------------------------------------------------------------------------------------

<img width="926" height="402" alt="image" src="https://github.com/user-attachments/assets/665c60d3-06a1-4d22-9122-7b8ffab19239" />


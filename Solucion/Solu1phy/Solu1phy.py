precio = float(input("Ingrese el precio del producto: "))
codigo = int(input("Ingrese el codigo de descuento (1=Estudiante, 2=Empleado, 3=Cliente frecuente): "))

if codigo == 1:
    descuento = 0.10
elif codigo == 2:
    descuento = 0.15
elif codigo == 3:
    descuento = 0.20
else:
    descuento = 0
    print("Codigo invalido. No se aplicara descuento.")

precio_final = precio * (1 - descuento)

if precio > 500:
    precio_final = precio_final * 0.95

print(f"El precio final es: {precio_final:.2f}")


nota = int(input("Ingrese una nota (0-20): "))

if nota < 0 or nota > 20:
    print("Error: Nota fuera de rango")
else:
    if 0 <= nota <= 10:
        print("Desaprobado")
    elif 11 <= nota <= 13:
        print("Regular")
    elif 14 <= nota <= 17:
        print("Bueno")
    elif 18 <= nota <= 20:
        print("Excelente")

    if nota >= 14 and nota % 2 == 0:
        print("Buen desempeno con nota par")
    if nota % 2 != 0 or nota < 11:
        print("Necesita reforzar")

    raiz = nota ** 0.5   
    cubo = nota ** 3     

    print(f"Raiz cuadrada: {raiz:.1f}")
    print(f"Cubo: {cubo}")


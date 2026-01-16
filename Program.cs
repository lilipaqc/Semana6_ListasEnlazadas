using System;

// Definición del Nodo
public class Nodo {
    public int Dato { get; set; } //aquí se guarda el número
    public Nodo Siguiente { get; set; } //guarda la conexión al siguiente
    public Nodo(int dato) { Dato = dato; Siguiente = null; }
}

public class ProgramaTarea {
    static void Main() {
        
        // EJERCICIO 1

        //Creación de la Lista
        Nodo cabeza1 = new Nodo(10); //Primer nodo
        cabeza1.Siguiente = new Nodo(20); //Segundo nodo
        cabeza1.Siguiente.Siguiente = new Nodo(30); //Tercer nodo

        //Lógica para contar
        int contador = 0; //empieza la cuenta en cero
        Nodo actual1 = cabeza1; //revisa desde la cabeza

        while (actual1 != null) { //Mientras no lleguemos al final vacío
            contador++; //Sumamos 1 al contador
            actual1 = actual1.Siguiente; // Saltamos al siguiente nodo
        }
        
        // MOSTRAR RESULTADO
        Console.WriteLine("--- EJERCICIO 1 ---");
        Console.WriteLine("Total de nodos encontrados: " + contador);
        Console.WriteLine(); // Espacio decorativo


        // EJERCICIO 3

        // Creación de la lista con datos
        Nodo cabeza3 = new Nodo(5);
        cabeza3.Siguiente = new Nodo(10);
        cabeza3.Siguiente.Siguiente = new Nodo(5); //Ponemos el 5 otra vez

        //configuramos la búsqueda
        int valorABuscar = 5; //Este es el número que queremos hallar
        int repeticiones = 0; // Contador de veces que aparece
        Nodo actual3 = cabeza3; // Empezamos desde el inicio

        //logica de la busqueda
        while (actual3 != null) { //recorremos toda la lista
            if (actual3.Dato == valorABuscar) { // Si el dato es igual al buscado
                repeticiones++; // Aumentamos la cuenta
            }
            actual3 = actual3.Siguiente; // Pasamos al siguiente nodo
        }

        //Se muestra el resultado segun lo que pide
        Console.WriteLine("--- EJERCICIO 3 ---");
        if (repeticiones > 0) {
            Console.WriteLine("El dato " + valorABuscar + " se encontro " + repeticiones + " veces.");
        } else {
            // Mensaje obligatorio si no se encuentra nada
            Console.WriteLine("Mensaje: El dato no fue encontrado.");
        }
    }
}
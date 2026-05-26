using ProyectodeNomina.Empleado;
using ProyectodeNomina.listaDeEmpleados;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace ProyectodeNomina
{
    class Program
    {
        static void Main(string[] args)
        {
            int opcion = 0;

            while (opcion !=6){
              

            Console.Clear();    
            Console.WriteLine("Bienvenido al sistema de nomina");
            Console.WriteLine("1. Agregar Empleado");
            Console.WriteLine("2. Reportes de pago semanal");
            Console.WriteLine("3. Actualizacion de Info. De empleados");
            Console.WriteLine("4. Prueba de 1000 empleados ");
            Console.WriteLine("5. Tiempo de busqueda medido");
            Console.WriteLine("6. Salir.");
            Console.WriteLine("Elejir Opcion:");

            opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {

                    case 1:
                        {

                            Console.Clear();
                            Console.WriteLine("Introduzca el nombre");
                            string nombre = Console.ReadLine();

                            Console.WriteLine("Introduzca el apellido");
                            string apellido = Console.ReadLine();

                            Console.WriteLine("Numero Seguero social");
                            string seguro = Console.ReadLine();

                         
                            Console.WriteLine("¿Que tipo de empleado desea añadir?");
                            Console.WriteLine("1. Asalariado");
                            Console.WriteLine("2. Por comision");
                            Console.WriteLine("3. Por horas");
                            Console.WriteLine("4. Asalariado por comision");
                            Console.WriteLine("5. Salir");
                            Console.WriteLine("Elejir Opcion:");

                            Empleados emp = null;
                            int tipo = int.Parse(Console.ReadLine());
                            switch (tipo)
                            {
                                case 1:

                                    emp = new EmpleadosAsalariados();

                                    emp.primerNombre = nombre;
                                    emp.primerApellido = apellido;
                                    emp.numeroSeguroSocial = seguro;

                                    ((EmpleadosAsalariados)emp).salarioSemanal = LectorDec("Digite el salario semanal");

                                    Console.WriteLine("Empleado agregado correctamente");
                                    Console.WriteLine($"Pago semanal: {emp.calPago()}");
                                    Console.ReadKey();
                                    break;
                                case 2:

                                    emp = new EmpleadosPorComision();
                                    emp.primerNombre = nombre;
                                    emp.primerApellido = apellido;
                                    emp.numeroSeguroSocial = seguro;
                                    ((EmpleadosPorComision)emp).ventaBrutas = LectorDec("Digite la venta bruta");
                                    ((EmpleadosPorComision)emp).TarifaComision = LectorInt("Digite el valor de la tarifa entre un numero de 0% a 100%");
                                    Console.WriteLine("Empleado agregago correctamente");
                                    Console.WriteLine($"Pago semanal: {emp.calPago()}");
                                        Console.ReadKey();
                                    break;


                                case 3:
                                    emp = new EmpleadosPorHora();
                                    emp.primerNombre = nombre;
                                    emp.primerApellido = apellido;
                                    emp.numeroSeguroSocial = seguro;
                                    ((EmpleadosPorHora)emp).sueldoPorHora = LectorDec("Digite su sueldo por hora");
                                    ((EmpleadosPorHora)emp).horasTrabajadas = LectorInt("Digite sus trabajadas");
                                    Console.WriteLine("Empleado agregago correctamente");
                                    Console.WriteLine($"Pago semanal: {emp.calPago()}");
                                    Console.ReadKey();
                                    break;

                                case 4:

                                    emp = new EmpleadosAsalariadosPorComision();
                                    emp.primerNombre = nombre;
                                    emp.primerApellido = apellido;
                                    emp.numeroSeguroSocial = seguro;
                                    ((EmpleadosAsalariadosPorComision)emp).ventaBrutas = LectorDec("Digite la venta bruta");
                                    ((EmpleadosAsalariadosPorComision)emp).TarifaComision = LectorInt("Digitte la tarifa");
                                    ((EmpleadosAsalariadosPorComision)emp).salarioBase = LectorDec("Digite su salario Base");
                                    Console.WriteLine("Empleado agregago correctamente");
                                    Console.WriteLine($"Pago semanal: {emp.calPago()}");
                                    Console.ReadKey();
                                    break;

                            }

                            if (emp != null)
                            {

                                ListaEmpleados.listEmp.Add(emp);

                            }
                        }
                        break;


                    case 2:

                        Reportes();



                        break;

                    case 3:
                        actualizaEmp();
                        break;

                    case 4:
                        Generar1000Empleados();

                        break;

                    case 5:
                        MedirTiempoBusqueda();
                        
                        break;
                    case 6:
                        Console.WriteLine("Fuera de mi programa");
                        break;
                    default:
                     
                        break;
                        
                }
            }
        }

        static void Reportes()
        {
            Console.Clear();
            Console.WriteLine("Reportes semanales");

            foreach (var elian in ListaEmpleados.listEmp)
            {
                Console.WriteLine("Nombre: " + elian.primerNombre);
                Console.WriteLine("Apellido: " + elian.primerApellido);
                Console.WriteLine("Numero seguro social: " + elian.numeroSeguroSocial);
                Console.WriteLine(elian.TipoEmpleado);
                Console.WriteLine("Pago Semanal: " + elian.calPago());
                Console.WriteLine("");
                Console.ReadKey();


            }


        }
        static void actualizaEmp()
        {
            Console.Clear(); 
            Console.Write("Digite el numero de seguro social: ");
            string seguro = Console.ReadLine();

            Empleados empleadoEncontrado =   ListaEmpleados.listEmp.Find(e => e.numeroSeguroSocial == seguro);
         
            if (empleadoEncontrado != null)
            {

                if (empleadoEncontrado is EmpleadosPorHora empHora)
                {
                    Console.Write("Nuevas horas trabajadas: ");
                    empHora.horasTrabajadas = int.Parse(Console.ReadLine());

                    Console.Write("Nuevo Sueldo por hora: ");
                    empHora.sueldoPorHora = int.Parse(Console.ReadLine());

                    Console.WriteLine($"Nuevo pago: {empHora.calPago()}");

                }
                else if (empleadoEncontrado is EmpleadosAsalariados empAsalariado)
                {
                    empAsalariado.salarioSemanal =
                        LectorDec("Digite el nuevo salario semanal");

                    Console.WriteLine("Pago actualizado correctamente");
                    Console.WriteLine($"Nuevo pago: {empAsalariado.calPago()}");
                }
                else if (empleadoEncontrado is EmpleadosPorComision empComision)
                {
                    empComision.ventaBrutas =
                        LectorDec("Digite las nuevas ventas brutas");

                    empComision.TarifaComision =
                        LectorDec("Digite la nueva tarifa de comision");

                    Console.WriteLine("Pago actualizado correctamente");
                    Console.WriteLine($"Nuevo pago: {empComision.calPago()}");
                }
                else if (empleadoEncontrado is EmpleadosAsalariadosPorComision empAsaCom)
                {
                    empAsaCom.ventaBrutas =
                        LectorDec("Digite las nuevas ventas brutas");

                    empAsaCom.TarifaComision =
                        LectorDec("Digite la nueva tarifa");

                    empAsaCom.salarioBase =
                        LectorDec("Digite el nuevo salario base");

                    Console.WriteLine("Pago actualizado correctamente");
                    Console.WriteLine($"Nuevo pago: {empAsaCom.calPago()}");
                }
                Console.WriteLine("Empleado actualizado correctamente");
                Console.ReadKey();
            }
            else
            {
                Console.WriteLine("Empleado no encontrado");
                Console.ReadKey();
            }
         
        }
        static void MedirTiempoBusqueda()
        {
            Console.Clear();

            Console.Write("Digite el NSS a buscar: ");
            string seguro = Console.ReadLine();

            Stopwatch sw = Stopwatch.StartNew();

            var empleado = ListaEmpleados.listEmp
                .FirstOrDefault(e => e.numeroSeguroSocial == seguro);

            sw.Stop();

            if (empleado != null)
            {
                Console.WriteLine($"Empleado encontrado: {empleado.primerNombre}");
            }
            else
            {
                Console.WriteLine("Empleado no encontrado");
            }
            Console.WriteLine($"Tiempo de búsqueda: {sw.Elapsed.TotalMilliseconds} ms");

            Console.ReadKey();
        }

        static void Generar1000Empleados()
        {
            ListaEmpleados.listEmp.Clear();

            Random random = new Random();

            for (int i = 1; i <= 250; i++)
            {
                EmpleadosAsalariados emp = new EmpleadosAsalariados()
                {
                    primerNombre = $"Empleado Asalariado {i}",
                    primerApellido = "Prueba",
                    numeroSeguroSocial = $"026{i}",
                    salarioSemanal = random.Next(500, 25000),
              
                };

                ListaEmpleados.listEmp.Add(emp);
            }
            for (int i = 1; i <= 250; i++)
            {
                EmpleadosPorHora emp = new EmpleadosPorHora()
                {
                    primerNombre = $"Empleado por Hora{i}",
                    primerApellido = "Prueba",
                    numeroSeguroSocial = $"027{i}",
                    sueldoPorHora = random.Next(10, 30),
                    horasTrabajadas = random.Next(30, 55)
                };

                ListaEmpleados.listEmp.Add(emp);
            }
            for (int i = 1; i <= 250; i++)
            {
                EmpleadosAsalariadosPorComision emp = new EmpleadosAsalariadosPorComision()
                {
                    primerNombre = $"Empleado Asalariado por comision{i}",
                    primerApellido = "Prueba",
                    numeroSeguroSocial = $"402{i}",
                    TarifaComision = random.Next(0, 100),
                    ventaBrutas = random.Next(500, 10000),
                    salarioBase = random.Next(1000, 10000)
                };

                ListaEmpleados.listEmp.Add(emp);
            }
            for (int i = 1; i <= 250; i++)
            {
                EmpleadosPorComision emp = new EmpleadosPorComision()
                {
                    primerNombre = $"Empleado asalariado por comisiom{i}",
                    primerApellido = "Prueba",
                    numeroSeguroSocial = $"100{i}",
                    TarifaComision = random.Next(0, 100),
                    ventaBrutas = random.Next(500, 10000)
                };

                ListaEmpleados.listEmp.Add(emp);
            }

            Console.WriteLine("1000 empleados generados correctamente (Presione para continuar).");
            Console.ReadKey();
        }

        static decimal LectorDec(string texto) 
        {
            Console.Write($"{texto}: ");
            return decimal.Parse(Console.ReadLine());        
        
        }
        static int LectorInt(string texto)
        {
            Console.Write($"{texto}: ");
            return int.Parse(Console.ReadLine());

        }



    }
}

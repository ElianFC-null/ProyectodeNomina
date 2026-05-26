using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ProyectodeNomina.Empleado
{
    public abstract class Empleados
    {
        public string numeroSeguroSocial { get; set; }
        public string primerNombre { get; set; }
        public string primerApellido { get; set; }
        public abstract string TipoEmpleado { get; }
        public abstract decimal calPago();
    
    }
    public class EmpleadosAsalariados : Empleados
    {
        public decimal salarioSemanal { get; set; }
        //En mi antigua clase de P1 el getter y setter era mas largo que esto

        public override string TipoEmpleado => "Empleado Asalariado";

        public override decimal calPago()
        {

            return salarioSemanal;

        }

    }
    public class EmpleadosPorHora : Empleados
    {
        public decimal sueldoPorHora {get; set; }
        public int  horasTrabajadas { get; set; }

        public override string TipoEmpleado => "Empleado por Hora";


        public override decimal calPago() {

            if (horasTrabajadas <= 40) {

                return sueldoPorHora * horasTrabajadas;
            
            }
            return (sueldoPorHora * 40) + (sueldoPorHora * 1.5m * (horasTrabajadas - 40));
        
        }
    }

    public class EmpleadosPorComision : Empleados
    {

        public decimal ventaBrutas { get; set; }

        private decimal tarifaComision;
        public override string TipoEmpleado => "Empleado por Comision";

        public decimal TarifaComision  
        {
            get { return tarifaComision; }
            set
            {
                if (value < 0 || value > 100)
                    throw new ArgumentException("La tarifa debe estar entre 0 y 100");
                tarifaComision = value;
            }
        }
        public override decimal calPago()
        {

            return ventaBrutas * (tarifaComision/ 100);

        }

    }

    public class EmpleadosAsalariadosPorComision : Empleados
    {
        public decimal ventaBrutas { get; set; }
        private decimal tarifaComision { get; set; }
        public decimal salarioBase { get; set; }

        public override string TipoEmpleado => "Empleado Asalariado por comision";

        public decimal TarifaComision
        {
            get { return tarifaComision; }
            set
            {
                if (value < 0 || value > 100)
                    throw new ArgumentException("La tarifa debe estar entre 0 y 100");
                tarifaComision = value;
            }
        }//La tarifa se representan en porcentajes segun investigue

        public override decimal calPago()
        {
            return (ventaBrutas * (tarifaComision / 100)) + salarioBase + (salarioBase * 0.10m);
        }
    }
}

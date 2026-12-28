using DesignPatterns._01_Creational.Day_3_Factory_Method.Interfaces;
using DesignPatterns._01_Creational.Day_3_Factory_Method.ConcreteProducts;

namespace DesignPatterns._01_Creational.Day_3_Factory_Method.FactoryMethod
{
    public abstract class AppointmentFactory
    {
        public IAppointment ProcessAppointment()
        {
            // Deferring structural instantiation details to the derived child classes
            IAppointment appointment = CreateAppointment();
            return appointment;
        }

        // The polymorphic overridable Factory Method
        protected abstract IAppointment CreateAppointment();
    }

    public class CheckupAppointmentFactory : AppointmentFactory
    {
        protected override IAppointment CreateAppointment() => new CheckupAppointment();
    }

    public class OrthodonticAppointmentFactory : AppointmentFactory
    {
        protected override IAppointment CreateAppointment() => new OrthodonticAppointment();
    }

    public class RootCanalAppointmentFactory : AppointmentFactory
    {
        protected override IAppointment CreateAppointment() => new RootCanalAppointment();
    }
}

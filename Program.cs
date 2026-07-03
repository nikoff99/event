using System.Security.Cryptography;

namespace ConsoleApp1{
    class AlarmSystem{
        public event Action? AlarmStarted;

        public void StartAlarm(){
            Console.WriteLine("ALARM STARTED:");
            Console.Beep(800, 800);
            AlarmStarted?.Invoke();
        }
    }

    class SMSService{
        public void SendSMS(){
            Console.WriteLine("SMS Alarm Worked");
        }

    }

    class SecurityService{
        public void SendSecurity(){
            Console.WriteLine("Security Alarm Worked");
        }
    }

    class FireDepartment{
        public void SendFD(){
            Console.WriteLine("FireDepartment Alarm Worked");
        }
    }

    internal class Program{
        static void Main(string[] args){
            //  *  Evin     *
            //  *  Parolu:   *
            //  *  17711    *
            //  *           *
            //  * * * * * * *



            AlarmSystem alarm = new AlarmSystem();

            SMSService sms = new SMSService();

            SecurityService security = new SecurityService();

            FireDepartment fire = new FireDepartment();

            bool smsSubscribed = false;
            bool securitySubscribed = false;
            bool fireSubscribed = false;

            Console.Write("1-Basic task check\n2-Intresting task check\nChoose:");
            int version_choice = Convert.ToInt32(Console.ReadLine());

            if (version_choice == 1) {
                while (true){
                    Console.WriteLine();
                    Console.Write("1-Sms Service\n2-Security Service\n3-Fire Department\n4-Start Alarm\n0-Exit\nChoose:");

                    string? choice = Console.ReadLine();
                    Console.WriteLine();

                    switch (choice)
                    {
                        case "1":
                            if (smsSubscribed == false)
                            {
                                alarm.AlarmStarted += sms.SendSMS;
                                smsSubscribed = true;
                                Console.WriteLine("Subscribed to SMS Service");
                            }
                            else
                            {
                                alarm.AlarmStarted -= sms.SendSMS;
                                smsSubscribed = false;
                                Console.WriteLine("unsubscribed from SMS Service");
                            }
                            break;

                        case "2":
                            if (securitySubscribed == false)
                            {
                                alarm.AlarmStarted += security.SendSecurity;
                                securitySubscribed = true;
                                Console.WriteLine("Subscribed to Security Service");
                            }
                            else
                            {
                                alarm.AlarmStarted -= security.SendSecurity;
                                securitySubscribed = false;
                                Console.WriteLine("unsubscribed from Security Service");
                            }
                            break;

                        case "3":
                            if (fireSubscribed == false)
                            {
                                alarm.AlarmStarted += fire.SendFD;
                                fireSubscribed = true;
                                Console.WriteLine("Subscribed to Fire Department");
                            }
                            else
                            {
                                alarm.AlarmStarted -= fire.SendFD;
                                fireSubscribed = false;
                                Console.WriteLine("unsubscribed from Fire Department");
                            }
                            break;

                        case "4":
                            alarm.StartAlarm();
                            break;

                        case "0":
                            break;

                        default:
                            Console.WriteLine("Wrong choice");
                            break;
                    }
                }
            }
            else if (version_choice == 2) {

                alarm.AlarmStarted += sms.SendSMS;
                alarm.AlarmStarted += security.SendSecurity;
                alarm.AlarmStarted += fire.SendFD;

                int remain_attempt = 3;

                while (true) {
                    if (remain_attempt == 0){
                        Console.Beep(800, 800);
                        alarm.StartAlarm();
                        break;
                    }

                    Console.Write("\nEnter the parol of home(5 number):");
                    int password_ofhome = Convert.ToInt32(Console.ReadLine());

                    if (password_ofhome == 17711){
                        Console.WriteLine("Acces Guarranted");
                        break;
                    }
                    else {
                        remain_attempt--;
                        Console.WriteLine("Reamin Chances: " + remain_attempt);
                    }
                }

            }



        }
    }
}

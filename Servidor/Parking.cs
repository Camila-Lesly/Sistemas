using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servidor
{
    internal class Parking
    {
        private static string[] electricParkingSlots = new string[10];
        private static string[] parkingSlots = new string[90];
        private static Object lockObject = new Object();

        public static bool IsElectricSlotAvailable()
        {
            bool isAvailable = false;
            lock (lockObject)
            {
                for (int i = 0; i < electricParkingSlots.Length; i++)
                {
                    if (electricParkingSlots[i] == null)
                    {
                        isAvailable = true;
                        break;
                    }
                }
            }
            return isAvailable;
        }

        public static bool IsNormalSlotAvailable()
        {
            bool isAvailable = false;
            lock (lockObject)
            {
                for (int i = 0; i < parkingSlots.Length; i++)
                {
                    if (parkingSlots[i] == null)
                    {
                        isAvailable = true;
                        break;
                    }
                }
            }
            return isAvailable;
        }

        public static int ReserveElectricSlot(string name)
        {
            int slot = -1;
            lock (lockObject)
            {
                for (int i = 0; i < electricParkingSlots.Length; i++)
                {
                    if (electricParkingSlots[i] == null)
                    {
                        electricParkingSlots[i] = name;
                        slot = i;
                        break;
                    }
                }
            }
            return slot;
        }

        public static int ReserveNormalSlot(string name)
        {
            int slot = -1;
            lock (lockObject)
            {
                for (int i = 0; i < parkingSlots.Length; i++)
                {
                    if (parkingSlots[i] == null)
                    {
                        parkingSlots[i] = name;
                        slot = i + electricParkingSlots.Length;
                        break;
                    }
                }
            }
            return slot;
        }
    }
}

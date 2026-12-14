using System.Threading.Tasks;
using UnityEngine;

namespace Racing
{
    public class CarChassis : MonoBehaviour
    {
        [SerializeField]
        private WheelAxle[] wheelAxles;
        public float MotorTorque;
        public float BreakTorque;
        public float SteerAngle;

        private void FixedUpdate()
        {
            UpdateWheelAxles();
        }

        private void UpdateWheelAxles()
        {
            for (int i = 0; i < wheelAxles.Length; i++)
            {
                wheelAxles[i].Update();

                wheelAxles[i].ApplyMotorTorque(MotorTorque);
                wheelAxles[i].ApplySteerAngle(SteerAngle);
                wheelAxles[i].ApplyBreakTorque(BreakTorque);
            }
        }
    }
}

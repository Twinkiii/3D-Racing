using System.Threading.Tasks;
using UnityEngine;

namespace Racing
{
    public class CarChassis : MonoBehaviour
    {
        [SerializeField]
        private WheelAxle[] wheelAxles;

        [SerializeField]
        private float wheelBaseLength;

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
                wheelAxles[i].ApplySteerAngle(SteerAngle, wheelBaseLength);
                wheelAxles[i].ApplyBreakTorque(BreakTorque);
            }
        }
    }
}

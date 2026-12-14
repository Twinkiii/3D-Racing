using UnityEngine;

namespace Racing
{
    [RequireComponent(typeof(CarChassis))]
    public class Car : MonoBehaviour
    {
        [SerializeField]
        private float maxMotorTorque;

        [SerializeField]
        private float maxSteerAngle;

        [SerializeField]
        private float maxBrakeTorque;

        private CarChassis chassis;
        public float ThrottleControl;
        public float SteerControl;
        public float BrakeControl;
        public float HandBrakeControl;

        private void Start()
        {
            chassis = GetComponent<CarChassis>();
        }

        void Update()
        {
            chassis.MotorTorque = maxMotorTorque * ThrottleControl;
            chassis.SteerAngle = maxSteerAngle * SteerControl;
            chassis.BreakTorque = maxBrakeTorque * BrakeControl;
        }
    }
}

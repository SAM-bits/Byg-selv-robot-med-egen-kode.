using Byg_selv_med_Class_prøve;
using System;
using System.Collections.Generic;
using System.Text;

namespace Byg_selv_robot
{
    public class Robot
    {
        private Off _turnoff;
        private Body _body;
        private Head _head;
        private Eye _leftEye, _rightEye;
        private Arm _leftArm, _rightArm;
        private Leg _leftLeg, _rightLeg;
        public Robot()
        {
            _body = new Body();
            _head = new Head();
            _leftEye = new Eye();
            _rightEye = new Eye();
            _leftArm = new Arm();
            _rightArm = new Arm();
            _leftLeg = new Leg();
            _rightLeg = new Leg();
            _turnoff = new Off();



        }

        public void Start()
        {
            _body.HeartBeat();
            

        }

        public void Blink()
        {

            _leftEye.Blink();

        }
        public void Walk()
        {

            _leftLeg.Walk();

        }

        public void Wave()
        {

            _leftArm.Wave();
        }

        public void Off()
        {
            _turnoff.TurnOff();

        }
    }

    }

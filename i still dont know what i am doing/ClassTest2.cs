using Microsoft.Win32;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;
using SolidWorks.Interop.swpublished;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace i_still_dont_know_what_i_am_doing
{
    public class ClassTest2 : SwAddin
    {
        SldWorks swApp;
        int SessionCookie;
        ICommandManager commandManager;

        #region connection banao
        public bool ConnectToSW(object ThisSW, int Cookie)
        {
            swApp = ThisSW as SldWorks;
            swApp.SetAddinCallbackInfo2(0, this, Cookie);
            SessionCookie = Cookie;
            commandManager = swApp.GetCommandManager(SessionCookie);

            // command group banana
            var title = "honeycomb";
            var tooltip = "gives you edge ka info";
            var cmdGroupErr = 0;
            bool prever = true;

            ICommandGroup cmdGroup = commandManager.CreateCommandGroup2(SessionCookie, title, tooltip, "", -1, prever, ref cmdGroupErr);


            int cmdIndex = cmdGroup.AddCommandItem2("map", -1, "bhai edge ka info dega", "edge!!!", 0, "RunFunction", "Enabler", 0, (int)swCommandItemType_e.swMenuItem);
            cmdGroup.HasToolbar = true;
            cmdGroup.HasMenu = true;
            cmdGroup.Activate();

            swApp.AddMenuPopupItem2((int)swDocumentTypes_e.swDocPART, SessionCookie, cmdIndex, "edge ", "RunMainFunction", "", "edge ka info dega re", "");

            return true;
        }

        

        public void RunFunction()
        {
            double[][] verticesuv = { new double[] { 0, 0 } };

            ModelDoc2 Part = (ModelDoc2)swApp.ActiveDoc;
            if (Part == null)
            {
                Console.WriteLine("No active document found.");
                return;
            }

            SelectionMgr swSelectMgr = (SelectionMgr)Part.SelectionManager;
            Face2 swFace = (Face2)swSelectMgr.GetSelectedObject6(1, -1);
            Surface swSurface = (Surface)swFace.GetSurface();


            for (int i = 2; i < 6; i++)
            {
                Vertex point1 = (Vertex)swSelectMgr.GetSelectedObject6(i, -1);
                double[] xyzpoint1 = (double[])point1.GetPoint();
                double[] eval = (double[])swFace.ReverseEvaluate(xyzpoint1[0], xyzpoint1[1], xyzpoint1[2]);

                double[][] midguy = { new double[] { eval[0], eval[1] } };
                verticesuv = Concat(verticesuv, midguy);
            }


            SketchManager sketchMgr = (SketchManager)Part.SketchManager;
            sketchMgr.Insert3DSketch(true);

            Debug.Print("hi");
            double U1, V1;
            double a = (double)1.0 / 6.0;

            for (double i = 1; i < 6; i++)
            {
                U1 = a * i;
                for (double j = 1; j < 6; j++)
                {
                    V1 = a * j;
                    double[] RBI = Rbi(U1, V1, verticesuv[1][0], verticesuv[4][0], verticesuv[2][0], verticesuv[3][0], verticesuv[1][1], verticesuv[4][1], verticesuv[2][1], verticesuv[3][1]);
                    double[] xyz = (double[])swSurface.Evaluate(RBI[0], RBI[1], 0, 0);
                    Debug.Print("x " + xyz[0] + " y " + xyz[1] + " z " + xyz[2]);
                    SketchPoint point = sketchMgr.CreatePoint(xyz[0], xyz[1], xyz[2]);
                }

            }




            Debug.Print("hi");





            //double[] eval = (double[])swSurface.Evaluate(bounds[0], bounds[2], 1, 1);

            //Debug.Print("x " + eval[0] +" y " + eval[1] + " z " + eval[2]);

        }

        private int Enabler()
        {
            // Check if there is an active document
            ModelDoc2 activeDoc = (ModelDoc2)swApp.ActiveDoc;
            if (activeDoc == null)
            {
                return 0; // Disable the command
            }

            // Check if there is an edge selected
            SelectionMgr swSelectMgr = (SelectionMgr)activeDoc.SelectionManager;
            if (swSelectMgr.GetSelectedObjectCount2(-1) > 0)
            {
                // Check if the first selected object is an edge
                if (swSelectMgr.GetSelectedObjectType3(1, -1) == (int)swSelectType_e.swSelEDGES)
                {
                    return 1; // Enable the command
                }
            }

            return 0; // Disable the command
        }

        private static double[][] Concat(double[][] array1, double[][] array2)
        {
            int array1Length = array1.Length;
            int array2Length = array2.Length;

            double[][] result = new double[array1Length + array2Length][];
            int i = 0;
            for (; i < array1Length; i++)
                result[i] = array1[i];

            for (; i < array2Length + array1Length; i++)
                result[i] = array2[i - array1Length];

            return result;

        }

        private static double[] Rbi(double U1, double V1, double U000, double U001, double U010, double U011, double V000, double V001, double V010, double V011)
        {
            double Ru = ((1 - U1) * (((1 - V1) * U000) + (V1 * U001))) + ((U1) * (((1 - V1) * U010) + (V1 * U011)));
            double Rv = ((1 - U1) * (((1 - V1) * V000) + (V1 * V001))) + ((U1) * (((1 - V1) * V010) + (V1 * V011)));
            double[] Ruvbi = { Ru, Rv };

            return Ruvbi;
        }


        public bool DisconnectFromSW()
        {
            GC.Collect();
            swApp = null;

            return true;
        }
        #endregion

        #region com
        [ComRegisterFunction]
        private static void RegisterAssembly(Type t)
        {
            string Path = String.Format(@"SOFTWARE\SOLIDWORKS\AddIns\{0:b}", t);
            RegistryKey key = Registry.LocalMachine.CreateSubKey(Path);

            //startup int??
            key.SetValue(null, 0);
            key.SetValue("Title", "test!");
            key.SetValue("Description", "creatng a grid");
        }

        [ComUnregisterFunction]
        private static void UnregisterAssembly(Type t)
        {
            string Path = String.Format(@"SOFTWARE\SOLIDWORKS\AddIns\{0:b}", t);
            Registry.LocalMachine.DeleteSubKey(Path);
        }

        #endregion

    }
}

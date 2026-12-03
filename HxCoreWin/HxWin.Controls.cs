using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HxCore.Win
{
    partial class HxWin
    {
        #region Windows Control Event
        public static bool? SetControlEvent_KeyPress_OnlyNumberic(object sender, KeyPressEventArgs e)
        {
            bool? Result = null;
            if (sender != null && e != null)
            {
                //숫자만 입력되도록 필터링
                char keyChar = e.KeyChar;
                if (!(char.IsDigit(keyChar) || e.KeyChar == Convert.ToChar(Keys.Back) || e.KeyChar == Convert.ToChar(Keys.Delete)))    //숫자와 백스페이스, 삭제를 제외한 나머지를 바로 처리
                {
                    e.Handled = true;
                }
                Result = e.Handled;
            }
            return Result;
        }

        public static bool? SetControlEvent_KeyPress_EscapeToClear(Control cmp, KeyPressEventArgs e)
        {
            bool? Result = null;
            if (cmp != null && e != null)
            {
                if (e.KeyChar == Convert.ToChar(Keys.Escape))
                {
                    cmp.Text = null;
                    e.Handled = true;
                }
                Result = e.Handled;
            }
            return Result;
        }
        #endregion

        #region COM Property

        public static bool HasComDynamicProperty(dynamic comObject, string propertyName)
        {
            try
            {
                // InvokeMember를 통해 속성 읽기(GetProperty) 시도
                comObject.GetType().InvokeMember(
                    propertyName,
                    System.Reflection.BindingFlags.GetProperty,
                    null,
                    comObject,
                    null);
                return true;
            }
            catch (MissingMemberException)
            {
                return false;
            }
            catch (Exception)
            {
                // 기타 예외 처리 (권한 문제, 인자 필요 등)
                return false;
            }
        }
        [System.Runtime.InteropServices.ComImport]
        [System.Runtime.InteropServices.Guid("00020400-0000-0000-C000-000000000046")]
        [System.Runtime.InteropServices.InterfaceType(System.Runtime.InteropServices.ComInterfaceType.InterfaceIsIUnknown)]

        public interface IDispatch
        {
            int GetTypeInfoCount();
            [return: System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.Interface)]
            object GetTypeInfo([System.Runtime.InteropServices.In, System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.U4)] int iTInfo, [System.Runtime.InteropServices.In, System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.U4)] int lcid);
            [System.Runtime.InteropServices.PreserveSig]
            int GetIDsOfNames(
                [System.Runtime.InteropServices.In] ref Guid riid,
                [System.Runtime.InteropServices.In, System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.LPArray)] string[] rgszNames,
                [System.Runtime.InteropServices.In, System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.U4)] int cNames,
                [System.Runtime.InteropServices.In, System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.U4)] int lcid,
                [System.Runtime.InteropServices.Out, System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.LPArray)] int[] rgDispId);
        }

        public static bool HasComObjectProperty(object comObject, string propertyName)
        {
            if (comObject == null || !System.Runtime.InteropServices.Marshal.IsComObject(comObject))
                return false;

            if (comObject is IDispatch dispatch)
            {
                Guid iidNull = Guid.Empty;
                int[] dispIds = new int[1];
                // 0 (S_OK)이 반환되면 해당 이름의 멤버(속성 또는 메서드)가 존재함
                int hr = dispatch.GetIDsOfNames(ref iidNull, new[] { propertyName }, 1, 0, dispIds);
                return hr == 0;
            }

            return false;
        }

        #endregion
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommonUtility
{
    public static class CommonValidations
    {
        /// <summary>
        /// checks if passed string is in valid email id format or not
        /// </summary>
        /// <param name="emailId">string that represents the email id that is to be validated</param>
        /// <returns></returns>
        public static bool IsValidEmailId(params String[] emailIds)
        {
            bool result = true;
            foreach (String emailId in emailIds)
            {
                if (emailId == null || emailId.Trim() == "")
                {
                    result = false;
                    break;
                }
                else
                {
                    String[] split = emailId.Split('@');
                    if (!(split.Length == 2 && split[0].Length > 0 && split[1].Length > 0 && !split[1].StartsWith(".") && !split[1].EndsWith(".")))
                    {
                        result = false;
                        break;
                    }
                }
                if (!result)
                    break;
            }
            return result;
        }
        public static bool ContainsOnlyAlphabet(params String[] inputs)
        {
            bool result = true;
            for (int i = 0; i < inputs.Length; i++)
            {
                String input = inputs[i];
                if (input == null || input.Trim() == "")
                {
                    result = false;
                    break;
                }
                else
                {
                    input = input.ToUpper();
                    foreach (char ch in input)
                    {
                        if (ch < 'A' || ch > 'Z')
                        {
                            result = false;
                            break;
                        }
                    }
                    if (result)
                        break;
                }
            }
            return result;
        }
        public static bool ContainsOnlyAlphabet(char[] excludedChars, params String[] inputs)
        {
            if (excludedChars == null) excludedChars = new char[0];

            bool result = true;
            for (int i = 0; i < inputs.Length; i++)
            {
                String input = inputs[i];
                if (input == null || input.Trim() == "")
                {
                    result = false;
                    break;
                }
                else
                {
                    input = input.ToUpper();
                    foreach (char ch in input)
                    {
                        if ((ch < 'A' || ch > 'Z') && excludedChars.All(c => c != ch))
                        {
                            result = false;
                            break;
                        }
                    }
                    if (result)
                        break;
                }
            }
            return result;
        }
        public static bool ContainsOnlyNumber(params String[] inputs)
        {
            bool result = true;
            foreach (String input in inputs)
            {
                if (input == null || input.Trim() == "")
                {
                    result = false;
                    break;
                }
                foreach (char ch in input)
                {
                    if (ch < '0' || ch > '9')
                    {
                        result = false;
                        break;
                    }
                }
                if (!result)
                    break;
            }
            return result;
        }
        public static bool ContainsOnlyNumber(char[] excludedChars, params String[] inputs)
        {
            if (excludedChars == null) excludedChars = new char[0];
            bool result = true;
            foreach (String input in inputs)
            {
                if (input == null || input.Trim() == "")
                {
                    result = false;
                    break;
                }
                foreach (char ch in input)
                {
                    if ((ch < '0' || ch > '9') && excludedChars.All(c => c != ch))
                    {
                        result = false;
                        break;
                    }
                }
                if (!result)
                    break;
            }
            return result;
        }
        public static bool IsAlphaNumeric(params String[] inputs)
        {
            bool result = true;
            foreach (String input in inputs)
            {
                if (input != null && input.Length > 0)
                {
                    result = false;
                    break;
                }
                foreach (char ch in input)
                {
                    if ((ch < '0' || ch > '9') && (ch < 'A' || ch > 'Z') && (ch < 'a' || ch > 'z'))
                    {
                        result = false;
                        break;
                    }
                }
                if (!result)
                    break;
            }
            return result;
        }
        public static bool IsAlphaNumeric(char[] excludedChars, params String[] inputs)
        {
            bool result = true;
            foreach (String input in inputs)
            {
                if (input == null || input.Length == 0)
                {
                    result = false;
                    break;
                }
                foreach (char ch in input)
                {
                    if ((ch < '0' || ch > '9') && (ch < 'A' || ch > 'Z') && (ch < 'a' || ch > 'z') && excludedChars.All(c => c != ch))
                        result = false;
                        break;
                }
                if (!result)
                    break;
            }
            return result;
        }
        public static bool WithinRangeString(int minLength, int maxLength, params String[] inputs)
        {
            bool result = true;
            foreach (String input in inputs)
            {
                if (input == null || input.Length < minLength || input.Length > maxLength)
                {
                    result = false;
                    break;
                }
            }
            return result;
        }
        /// <summary>
        /// Tests each input parameter if this is between minimum and maximum length, if all inputs are between minLength and maxLentgth then returns true or false otherwise
        /// </summary>
        /// <param name="minLength"></param>
        /// <param name="maxLength"></param>
        /// <param name="inputs"></param>
        /// <returns></returns>
        public static bool WithinRangeNumber(int minLength, int maxLength, params int[] inputs)
        {
            bool result = true;
            foreach (int input in inputs)
            {
                if (input < minLength || input > maxLength)
                {
                    result = false;
                    break;
                }
            }
            return result;
        }
        /// <summary>
        /// to check if input string in contains any special characters or not, excluding alphabets and numbers
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public static bool ContainsSpecialCharacters(params String[] inputs)
        {
            bool result = false;
            for(int i = 0; i < inputs.Length; i++)
            {
                String input = inputs[i];
                if (input != null && input.Trim() != "")
                {
                    input = input.ToUpper();
                    foreach (char ch in input)
                    {
                        if (ch < '0' || (ch > '9' && ch < 'A') || ch > 'Z')
                        {
                            result = true;
                            break;
                        }
                    }
                    if (result)
                        break;
                }
            }
            return result;
        }
        /// <summary>
        /// checks if input string contains number or not.
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public static bool ContainsNumber(params String[] inputs)
        {
            bool result = false;
            foreach (String input in inputs)
            {
                if (input != null && input.Trim() != "")
                {
                    foreach (char ch in input)
                    {
                        if (ch >= '0' && ch <= '9')
                        {
                            result = true;
                            break;
                        }
                    }
                    if (result)
                        break;
                }
            }
            return result;
        }
        /// <summary>
        /// Checks if any input is empty or not. if any one parameters is empty or null then returns true or false other wise
        /// </summary>
        /// <param name="inputs"></param>
        /// <returns></returns>
        public static bool IsAnyEmpty(params String[] inputs)
        {
            bool result = false;
            foreach (String input in inputs)
            {
                if (input == null || input.Trim() == "")
                {
                    result = true;
                    break;
                }
            }
            return result;
        }
        /// <summary>
        /// To check if filename is image file name or not, if file name is image then returns true or false otherwise
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        public static bool IsImageExtension(String fileName)
        {
            //making filename variable all characters to upper case before testing
            fileName = fileName.ToUpper();
            //all image file name extensions assigning to array, so that we can test one by one all extensions against file name
            String[] imageExtensions = new String[] { "JPG","JPEG", "EXIF", "JFIF", "TIFF", "GIF", "BMP", "PNG", "PPM", "PGM", "PBM", "PNM", "WEBP", "HEIF", "BAT", "BPG", "CGM", "SVG" };
            return imageExtensions.Any(ext => fileName.EndsWith("." + ext));
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace WordCharLetterCountersOOPFun
{
    internal class WordTools
    {
        //Word Counter
        public int WordCounter(string words)
        {
            int wordCount = 0;

            //Split the string into separate words to make it easier to count
            string[] individualWords = words.Split(" ");

            wordCount = individualWords.Length;

            return wordCount;
        }

        //Character Counter
        public int CharacterCounter(string words)
        {
            int characterCount = 0;
            characterCount = words.Length;
            return characterCount;
        }

        //Alphabet Counter
        public void AlphabetCounter(string words)
        {

            int[] letters = new int[26]; /* setting up 26 slots for the alphabets, starting with 'a' and going to 'z' */

            //Loop through the entire string
            for (int i = 0; i < words.Length; i++)
            {

                char c = words[i];

                c = Char.ToLower(c);    //Here we're lowercasing whatever letter we get

                if (c >= 97 && c <= 122) /* Check to make sure it is a lower case letter
                                          *Using the value given is ASCII to compare from lower case a to z 
                                          and ignoring all other cases */
                {
                    letters[(c - 97)]++; /*Basically 'a' is 97 in ASCII so we're saying whenever we come through a letter 
                                         take out 97 from that letter's ASCII value and the remainder will be the index where
                                         that letter will live in (i.e. letters[indexArray]).
                                         E.g. if we get a letter 'd', that's 100 in ASCII so 100 - 97 equals 3 therefore 'd' is 
                                         stored in letters[3] and at each occurence of 'd' letters[3] is counted up, like the 
                                         3 doesn't become a 4 but that means we have letters[3] that many times and such is
                                         how we are counting the letters */
                }
            }

            //Print results from the array
            for (int i = 0; i < letters.Length; i++)
            {
                char letter = (char)(i + 97);   /* Converting (i+97) to char
                                                 * also we're doing (i+97) to get the alphabet letter as above we did
                                                 (i-97) to store them as index in the array, now we're adding by the 97
                                                 to get back their actual value which is ASCII. 
                                                 E.g. for letters[3] if we add 97 to the 3 it gives us 100 which is 'd' ASCII */

                Console.WriteLine(letter + ": " + letters[i]);
            }

        }

    }



}

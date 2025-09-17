using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Agile_CodeSmellsRefactoring.Names
{
    internal class Example
    {
        // TODO: überarbeiten Sie die Methode bzgl. "Poor Names"	
        public BufferedImage createJavaCodeGeekImage(String filename, int breite, int hoehe)
        {

            BufferedImage bufferedImage = new BufferedImage(breite, hoehe, BufferedImage.TYPE_INT_RGB);
            Graphics2D graphics = bufferedImage.createGraphics();
            graphics.setColor(Color.white);
            graphics.fillRect(0, 0, breite, hoehe);
            graphics.setColor(Color.black);
            graphics.fillOval(0, 0, breite, hoehe);
            graphics.setColor(Color.yellow);
            graphics.drawString("Java Code Geeks", 50, 120);
            graphics.dispose();

            File file = new File(filename);
            ImageIO.write(bufferedImage, "png", file);


            return bufferedImage;
        }

    }
}

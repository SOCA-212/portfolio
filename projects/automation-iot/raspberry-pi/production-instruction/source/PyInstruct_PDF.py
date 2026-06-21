# Version 1.2

import fitz
from PIL import ImageTk, Image

class PDF_Miner:
    def __init__(self, FilePath: str) -> None:
        self.FilePath = FilePath
        self.PDF = fitz.open(self.FilePath)
    
    def GetToC(self):
        items = self.PDF.get_toc()
        ToC = {"":["",""]}
        for item in items:
            IssueNo = int(item[1][6:item[1].find("–")])
            PageWise = int(item[1][item[1].find(":")+1:])
            PageNo = int(item[2])
            # temp = {IssueNo: [PageNo, PageWise]}
            ToC.update({IssueNo: [PageNo, PageWise]})
        ToC.pop("")
        return ToC
    
    @property
    def LastPage(self):
        return self.PDF.page_count

    def GetPDFPage(self, PageNo: int, PageWise: int):
        
        Page_Images = []
        if PageNo == 0:
            pix = ImageTk.PhotoImage()
        else:
            for page in self.PDF.pages(PageNo-1, PageNo + PageWise):
                pix = page.get_pixmap(matrix = fitz.Matrix(1.2 , 1.5)) #setup DPI here 
                #pix = page.get_pixmap(dpi=60)
                pix = Image.frombytes("RGB", [pix.width, pix.height], pix.samples)
                Page_Images.append(pix)
                # del pix
            
            combined_image = Image.new("RGB", (720, (1230+5)*PageWise), color='BLACK')
            #combined_image = Image.new("RGB", (455, (750+5)*PageWise), color='BLACK')
            y_offset = 0

            for img in Page_Images:
                combined_image.paste(img, (0, y_offset))
                y_offset += (img.size[1] + 5)

            del Page_Images
            return combined_image

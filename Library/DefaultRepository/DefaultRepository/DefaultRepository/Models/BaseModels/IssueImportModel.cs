namespace DefaultRepository.Models.BaseModels
{
    public class IssueImportModel
    {
        public int Position { get; set; } = 0;
        public string WorksheetName { get; set; }
        
        public string Row { get; set; }
        
        public string Column { get; set; }
        
        public string Error { get; set; }
        
        public string NameCell { get; set; }
        
        public IssueImportModel(int position , string row ,string worksheetName, string column, string nameCell , string error )
        {
            Position = position;
            WorksheetName = worksheetName;
            Row = row;
            Error = error;
            NameCell = nameCell;
            Column = column;
        }
    }
    

}

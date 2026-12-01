using System;
using System.Collections.Generic;
using Autodesk.Revit.DB;

namespace Sinotech_2025.SpeedTool
{
    internal sealed class AutoJoinOperation
    {
        private readonly Document doc;

        internal AutoJoinOperation(Document document) => doc = document;

        internal void Execute(string host, List<string> targets, bool unjoin)
        {
            var collector = new FilteredElementCollector(doc, doc.ActiveView.Id);
            var elements = FilterCondition(collector, host);
            if (elements.Count > 0)
                AutoJoinOrUnjoin(elements, targets, unjoin ? "取消接合" : "自動接合");
        }

        // 過濾條件
        private ICollection<Element> FilterCondition(FilteredElementCollector hostColl, string chooseCategory)
        {
            ICollection<Element> hostElems = new List<Element>();

            if (chooseCategory.Equals("柱")) // 柱+結構柱
            {
                ElementCategoryFilter columns = new ElementCategoryFilter(BuiltInCategory.OST_Columns);
                ElementCategoryFilter sColumns = new ElementCategoryFilter(BuiltInCategory.OST_StructuralColumns);
                LogicalOrFilter columnsFilter = new LogicalOrFilter(sColumns, columns);
                hostElems = hostColl.WherePasses(columnsFilter).WhereElementIsNotElementType().ToElements();
            }
            else if (chooseCategory.Equals("樑")) // 樑
            {
                hostElems = hostColl.OfCategory(BuiltInCategory.OST_StructuralFraming).WhereElementIsNotElementType().ToElements();
            }
            else if (chooseCategory.Equals("牆")) // 牆
            {
                hostElems = hostColl.OfCategory(BuiltInCategory.OST_Walls).WhereElementIsNotElementType().ToElements();
            }
            else if (chooseCategory.Equals("板")) // 板
            {
                hostElems = hostColl.OfCategory(BuiltInCategory.OST_Floors).WhereElementIsNotElementType().ToElements();
            }

            return hostElems;
        }
        // 執行透過BoundingBox找到的交錯元件自動接合, 或者取消接合
        private void AutoJoinOrUnjoin(ICollection<Element> element, List<string> tNsChecked, string joinOrUnjoin)
        {
            try
            {
                using (Transaction trans = new Transaction(doc))
                {
                    // 關閉警示視窗
                    FailureHandlingOptions options = trans.GetFailureHandlingOptions();
                    MyPreProcessor preproccessor = new MyPreProcessor();
                    options.SetClearAfterRollback(true);
                    options.SetFailuresPreprocessor(preproccessor);
                    trans.SetFailureHandlingOptions(options);
                    trans.Start(joinOrUnjoin);
                    foreach (Element elem in element)
                    {
                        // 找到選取元件的輪廓線
                        BoundingBoxXYZ bb = elem.get_BoundingBox(doc.ActiveView);
                        Outline outline = new Outline(bb.Min, bb.Max);

                        // 創建BoundingBoxIntersectsFilter找到其他與之交接的元件
                        BoundingBoxIntersectsFilter bbFilter = new BoundingBoxIntersectsFilter(outline);
                        // 只獲取可見視圖的元件
                        FilteredElementCollector bbColl = new FilteredElementCollector(doc, doc.ActiveView.Id);
                        // 排除點選元件本身
                        ICollection<ElementId> idsExclude = new List<ElementId>();
                        idsExclude.Add(elem.Id);
                        // 存放到容器內, 兩個都是快篩, 所以順序不重要  
                        ICollection<Element> bbElems = new List<Element>();
                        if (tNsChecked.Count.Equals(4))
                        {
                            bbElems = bbColl.Excluding(idsExclude).WherePasses(bbFilter).WhereElementIsNotElementType().ToElements();
                        }
                        else
                        {
                            foreach (string chooseCategory in tNsChecked)
                            {
                                IList<Element> elems = new List<Element>();
                                bbColl = new FilteredElementCollector(doc, doc.ActiveView.Id); // 清空儲存
                                if (chooseCategory.Equals("柱")) // 柱+結構柱
                                {
                                    ElementCategoryFilter columns = new ElementCategoryFilter(BuiltInCategory.OST_Columns);
                                    ElementCategoryFilter sColumns = new ElementCategoryFilter(BuiltInCategory.OST_StructuralColumns);
                                    LogicalOrFilter columnsFilter = new LogicalOrFilter(sColumns, columns);
                                    elems = bbColl.WherePasses(columnsFilter).Excluding(idsExclude).WherePasses(bbFilter).WhereElementIsNotElementType().ToElements();
                                    foreach (Element e in elems)
                                    {
                                        bbElems.Add(e);
                                    }
                                }
                                else if (chooseCategory.Equals("樑")) // 樑
                                {
                                    elems = bbColl.OfCategory(BuiltInCategory.OST_StructuralFraming).Excluding(idsExclude).WherePasses(bbFilter).WhereElementIsNotElementType().ToElements();
                                    foreach (Element e in elems)
                                    {
                                        bbElems.Add(e);
                                    }
                                }
                                else if (chooseCategory.Equals("牆")) // 牆
                                {
                                    elems = bbColl.OfCategory(BuiltInCategory.OST_Walls).Excluding(idsExclude).WherePasses(bbFilter).WhereElementIsNotElementType().ToElements();
                                    foreach (Element e in elems)
                                    {
                                        bbElems.Add(e);
                                    }
                                }
                                else if (chooseCategory.Equals("板")) // 板
                                {
                                    elems = bbColl.OfCategory(BuiltInCategory.OST_Floors).Excluding(idsExclude).WherePasses(bbFilter).WhereElementIsNotElementType().ToElements();
                                    foreach (Element e in elems)
                                    {
                                        bbElems.Add(e);
                                    }
                                }
                            }
                        }

                        foreach (Element interElem in bbElems)
                        {
                            try
                            {
                                if (joinOrUnjoin.Equals("取消接合"))
                                {
                                    JoinGeometryUtils.UnjoinGeometry(doc, elem, interElem);
                                }
                                else
                                {
                                    JoinGeometryUtils.JoinGeometry(doc, elem, interElem);
                                    if(elem is Floor)
                                    {
                                        JoinGeometryUtils.SwitchJoinOrder(doc, elem, interElem);
                                    }
                                    else if (interElem is Floor || interElem is Ceiling)
                                    {
                                        JoinGeometryUtils.SwitchJoinOrder(doc, elem, interElem);
                                    }
                                }
                            }
                            catch (ArgumentException)
                            {

                            }
                            catch (Exception)
                            {

                            }
                        }
                    }

                    trans.Commit();
                }
            }
            catch (Exception)
            {

            }
        }
        // 關閉警示視窗
        public class MyPreProcessor : IFailuresPreprocessor
        {
            FailureProcessingResult IFailuresPreprocessor.PreprocessFailures(FailuresAccessor failuresAccessor)
            {
                String transactionName = failuresAccessor.GetTransactionName();
                IList<FailureMessageAccessor> fmas = failuresAccessor.GetFailureMessages();
                if (fmas.Count == 0)
                {
                    return FailureProcessingResult.Continue;
                }
                if (transactionName.Equals("EXEMPLE"))
                {
                    foreach (FailureMessageAccessor fma in fmas)
                    {
                        if (fma.GetSeverity() == FailureSeverity.Error)
                        {
                            failuresAccessor.DeleteAllWarnings();
                            return FailureProcessingResult.ProceedWithRollBack;
                        }
                        else
                        {
                            failuresAccessor.DeleteWarning(fma);
                        }
                    }
                }
                else
                {
                    foreach (FailureMessageAccessor fma in fmas)
                    {
                        failuresAccessor.DeleteAllWarnings();
                    }
                }

                return FailureProcessingResult.Continue;
            }
        }
    }
}
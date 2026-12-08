using System.Collections.Generic;

using UnityEngine;
using UnityEditor.Graphing;
using UnityEditor.ShaderGraph;
using UnityEditor.ShaderGraph.Internal;
using UnityEditor.ShaderGraph.Drawing.Controls;


namespace AmazingAssets.ShaderGraphBaker
{
    internal class Enum
    {
        public enum Mode { Single, Sequence, Atlas, Array, Texture3D }
        public enum Type { ColorMap, Normal }        
        public enum Format { JPG, PNG, TGA, _, EXR, EXRZip}
        public enum Alpha { None, Original, GammaCorrected }
        public enum Resolution { _16, _32, _64, _128, _256, _512, _1024, _2048, _4096, _8192, _, Custom }
        public enum SuperSize { None, _2, _4 }
    }

    [Title("Amazing Assets", "Shader Graph Baker")]
    class Node : AbstractMaterialNode, IGeneratesBodyCode, IGeneratesFunction
    {
        public override string documentationURL => "https://docs.google.com/document/d/18kOp3puA07dLq4vB2lSVqMDNCeYslyxvtKcUtsP63_E";
         
        public override bool hasPreview { get { return true; } }


        const int InputSlotId = 0;
        public const int ImageCountSlotID = 1;
        public const int SlicesSlotID = 2;
        public const int RowsAndColumnsID = 3;
        public const int TimeInitialValueSlotID = 4;
        public const int TimeIncrementSlotID = 5;        
        public const int CustomResolutionSlotID = 6;
        const int OutputSlotId = 7;
        const string kInputSlotName = "Input";
        const string kImageCountSlotName = "Image Count";
        const string kSlicesSlotName = "Slices";
        const string kRowsAndColumnsSlotName = "Rows & Columns";
        const string kTimeInitialValueSlotName = "Time Initial Value";
        const string kTimeIncrementSlotName = "Time Increment";        
        const string kCustomResolutionSlotName = "Custom Resolution";
        const string kOutputSlotName = "Out";


        [SerializeField] float m_ImageCount = 10;
        [SerializeField] float m_Slices = 64;
        [SerializeField] float m_Rows = 10;
        [SerializeField] float m_Columns = 1;
        [SerializeField] float m_TimeInitialValue = 1;
        [SerializeField] float m_TimeIncrement = 1;        
        [SerializeField] float m_CustomResolution = 100;

        static bool isBaking = false;
        public string lastSavedFilePath = string.Empty; 


        [SerializeField]
        private Enum.Mode m_Mode = Enum.Mode.Single;
        [EnumControl("Mode")]
        public Enum.Mode Mode
        {
            get { return m_Mode; }
            set 
            {
                if (m_Mode == value)
                    return;

                m_Mode = value;

                UpdateNodeAfterDeserialization();
                Dirty(ModificationScope.Node);
            }
        } 
            
        [SerializeField]
        private Enum.Type m_TextureType = Enum.Type.ColorMap;
        [EnumControl("Type")]
        public Enum.Type TextureType
        {
            get { return m_TextureType; }
            set
            {
                if (m_TextureType == value)
                    return;

                m_TextureType = value;
                UpdateBakeButtonName();
                Dirty(ModificationScope.Topological);
            }
        }

        [SerializeField]
        private Enum.Format m_Format = Enum.Format.PNG;
        [EnumControl("Format")]
        public Enum.Format Format
        {
            get { return m_Format; }
            set
            {
                if (m_Format == value)
                    return;

                m_Format = value;

                m_OutputTexture.texture = null;

                UpdateBakeButtonName();
                Dirty(ModificationScope.Node);
            }
        }

        [SerializeField]
        private Enum.Alpha m_Alpha = Enum.Alpha.Original;
        [EnumControl("Alpha")]
        public Enum.Alpha Alpha
        {
            get { return m_Alpha; }
            set
            {
                if (m_Alpha == value)
                    return;

                m_Alpha = value;

                UpdateBakeButtonName();

                Dirty(ModificationScope.Node);
            }
        }

        [SerializeField]
        private Enum.Resolution m_Resolution = Enum.Resolution._1024;
        [EnumControl("Resolution")]
        public Enum.Resolution Resolution
        {
            get { return m_Resolution; }
            set
            {
                if (m_Resolution == value)
                    return;

                m_Resolution = value;

                UpdateNodeAfterDeserialization();
                Dirty(ModificationScope.Node);
            }
        }

        [SerializeField]
        private Enum.SuperSize m_SuperSize = Enum.SuperSize.None;
        [EnumControl("Super Size")]
        public Enum.SuperSize SuperSize
        {
            get { return m_SuperSize; }
            set
            {
                if (m_SuperSize == value)
                    return;

                m_SuperSize = value;

                Dirty(ModificationScope.Node);
            }
        }

        [ButtonControl()]
        int buttonControll { get; set; }
        public UnityEngine.UIElements.Button m_button;

        [SerializeField]
        private SerializableTexture m_OutputTexture = new SerializableTexture();
        [TextureControl("")]
        public Texture OutputTexture
        {
            get
            { 
                return m_OutputTexture.texture;
            }

            set
            {
                m_OutputTexture.texture = value;

                UpdateBakeButtonName();
                Dirty(ModificationScope.Node);
            }
        }

                          
        
        public Node()
        {
            name = "Shader Graph Baker";

            m_PreviewMode = PreviewMode.Preview2D;

            UpdateNodeAfterDeserialization();
        }
        public override void ValidateNode()
        {
            base.ValidateNode();

            UpdateBakeButtonName();
        }
        public sealed override void UpdateNodeAfterDeserialization()
        {
            AddSlot(new DynamicVectorMaterialSlot(InputSlotId, kInputSlotName, kInputSlotName, SlotType.Input, Vector3.zero));
            AddSlot(new DynamicVectorMaterialSlot(OutputSlotId, kOutputSlotName, kOutputSlotName, SlotType.Output, Vector3.zero, ShaderStageCapability.All, true));

            List<int> slotIDs = new List<int> { InputSlotId, OutputSlotId };


            RemoveSlotsNameNotMatching(slotIDs.ToArray(), true);

            switch (Mode)
            {
                case Enum.Mode.Sequence:
                    {
                        AddSlot(new Vector1MaterialSlot(ImageCountSlotID, kImageCountSlotName, kImageCountSlotName, SlotType.Input, m_ImageCount, ShaderStageCapability.All, string.Empty));
                        AddSlot(new Vector1MaterialSlot(TimeInitialValueSlotID, kTimeInitialValueSlotName, kTimeInitialValueSlotName, SlotType.Input, m_TimeInitialValue, ShaderStageCapability.All, string.Empty));
                        AddSlot(new Vector1MaterialSlot(TimeIncrementSlotID, kTimeIncrementSlotName, kTimeIncrementSlotName, SlotType.Input, m_TimeIncrement, ShaderStageCapability.All, string.Empty));

                        slotIDs.Add(ImageCountSlotID);
                        slotIDs.Add(TimeInitialValueSlotID);
                        slotIDs.Add(TimeIncrementSlotID);
                    }
                    break;

                case Enum.Mode.Array:
                case Enum.Mode.Texture3D:
                    {
                        AddSlot(new Vector1MaterialSlot(SlicesSlotID, kSlicesSlotName, kSlicesSlotName, SlotType.Input, m_Slices, ShaderStageCapability.All, string.Empty));
                        AddSlot(new Vector1MaterialSlot(TimeInitialValueSlotID, kTimeInitialValueSlotName, kTimeInitialValueSlotName, SlotType.Input, m_TimeInitialValue, ShaderStageCapability.All, string.Empty));
                        AddSlot(new Vector1MaterialSlot(TimeIncrementSlotID, kTimeIncrementSlotName, kTimeIncrementSlotName, SlotType.Input, m_TimeIncrement, ShaderStageCapability.All, string.Empty));                        

                        slotIDs.Add(SlicesSlotID);
                        slotIDs.Add(TimeInitialValueSlotID);
                        slotIDs.Add(TimeIncrementSlotID);                        
                    }
                    break;

                case Enum.Mode.Atlas:
                    {
                        AddSlot(new Vector2MaterialSlot(RowsAndColumnsID, kRowsAndColumnsSlotName, kRowsAndColumnsSlotName, SlotType.Input, new Vector2(m_Rows, m_Columns), ShaderStageCapability.All, "Rows", "Columns"));
                        AddSlot(new Vector1MaterialSlot(TimeInitialValueSlotID, kTimeInitialValueSlotName, kTimeInitialValueSlotName, SlotType.Input, m_TimeInitialValue, ShaderStageCapability.All, string.Empty));
                        AddSlot(new Vector1MaterialSlot(TimeIncrementSlotID, kTimeIncrementSlotName, kTimeIncrementSlotName, SlotType.Input, m_TimeIncrement, ShaderStageCapability.All, string.Empty));                        

                        slotIDs.Add(RowsAndColumnsID);
                        slotIDs.Add(TimeInitialValueSlotID);
                        slotIDs.Add(TimeIncrementSlotID);                        
                    }
                    break;

                default:
                    break;
            }

            if (Resolution == Enum.Resolution.Custom)
            {
                AddSlot(new Vector1MaterialSlot(CustomResolutionSlotID, kCustomResolutionSlotName, kCustomResolutionSlotName, SlotType.Input, m_CustomResolution, ShaderStageCapability.All, string.Empty));

                slotIDs.Add(CustomResolutionSlotID);
            }


            RemoveSlotsNameNotMatching(slotIDs.ToArray(), true);
        }
        string GetFunctionName()
        {
            return $"ShaderGraphBaker_{FindSlot<MaterialSlot>(InputSlotId).concreteValueType.ToShaderString()}";
        }
        public void GenerateNodeCode(ShaderStringBuilder sb, GenerationMode generationMode)
        {
            var inputValue = GetSlotValue(InputSlotId, generationMode);
            var outputValue = GetVariableNameForSlot(OutputSlotId);
            sb.AppendLine("{0} {1};", FindOutputSlot<MaterialSlot>(OutputSlotId).concreteValueType.ToShaderString(), outputValue);

            sb.AppendLine("{0}({1}, {2});", GetFunctionName(), inputValue, outputValue);
        }
        public void GenerateNodeFunction(FunctionRegistry registry, GenerationMode generationMode)
        {
            registry.ProvideFunction(GetFunctionName(), s =>
            {
                s.AppendLine("void {0}({1} In, out {2} Out)",
                    GetFunctionName(),
                    FindInputSlot<MaterialSlot>(InputSlotId).concreteValueType.ToShaderString(),
                    FindOutputSlot<MaterialSlot>(OutputSlotId).concreteValueType.ToShaderString());
                using (s.BlockScope())
                {
                    s.AppendLine(GetNodeFunctionBody());
                }
            });
        }           
        public override void CollectPreviewMaterialProperties(List<PreviewProperty> properties)
        {
            base.CollectPreviewMaterialProperties(properties);

             
            switch (Mode)
            {
                case Enum.Mode.Sequence:
                    {
                        float.TryParse(GetSlotValue(ImageCountSlotID, GenerationMode.ForReals), out m_ImageCount);
                        float.TryParse(GetSlotValue(TimeInitialValueSlotID, GenerationMode.ForReals), out m_TimeInitialValue);
                        float.TryParse(GetSlotValue(TimeIncrementSlotID, GenerationMode.ForReals), out m_TimeIncrement);
                    }
                    break;

                case Enum.Mode.Array:
                case Enum.Mode.Texture3D:
                    {
                        float.TryParse(GetSlotValue(SlicesSlotID, GenerationMode.ForReals), out m_Slices);
                        float.TryParse(GetSlotValue(TimeInitialValueSlotID, GenerationMode.ForReals), out m_TimeInitialValue);
                        float.TryParse(GetSlotValue(TimeIncrementSlotID, GenerationMode.ForReals), out m_TimeIncrement);                        
                    }
                    break; 

                case Enum.Mode.Atlas:
                    {
                        Vector2 rowsAndColumns = TextureBaker.StringToVector2(GetSlotValue(RowsAndColumnsID, GenerationMode.ForReals));
                        m_Rows = rowsAndColumns.x;
                        m_Columns = rowsAndColumns.y;

                        float.TryParse(GetSlotValue(TimeInitialValueSlotID, GenerationMode.ForReals), out m_TimeInitialValue);
                        float.TryParse(GetSlotValue(TimeIncrementSlotID, GenerationMode.ForReals), out m_TimeIncrement);                        
                    }
                    break;
                default:
                    break;
            }

            if (Resolution == Enum.Resolution.Custom)
            {
                float.TryParse(GetSlotValue(CustomResolutionSlotID, GenerationMode.ForReals), out m_CustomResolution);
            }
        }
        string GetNodeFunctionBody()
        {
            if (TextureType == Enum.Type.Normal)
            {
                switch (FindInputSlot<MaterialSlot>(InputSlotId).concreteValueType)
                {
                    case ConcreteSlotValueType.Vector3:
                    case ConcreteSlotValueType.Vector4:                    
                        {
                            if (isBaking)
                            {
                                return "{Out = float4(In.r * 0.5 + 0.5, In.g * 0.5 + 0.5, 1, 1);}";
                            }
                            else
                            {
                                if (QualitySettings.activeColorSpace == ColorSpace.Linear)
                                {
                                    return "{ float3 n = In.rgb * 0.5 + 0.5;" +
                                           "  float3 linearRGBLo = n / 12.92;" +
                                           "  float3 linearRGBHi = pow(max(abs((n + 0.055) / 1.055), 1.192092896e-07), float3(2.4, 2.4, 2.4)); " +
                                           "  Out = float3(n <= 0.04045) ? linearRGBLo : linearRGBHi;}";
                                }
                                else
                                {
                                    return "{Out = float4(In.r * 0.5 + 0.5, In.g * 0.5 + 0.5, 1, 1);}";
                                }
                            }
                        }

                    default: return "{Out = In;}";
                }
            }
            else
            {
                return "{Out = In;}";
            }
        }
         
        public void UpdateBakeButtonName()
        {
            if (m_button != null)
            {
                bool buttonEnabled = true;

                if (TextureType == Enum.Type.ColorMap || CanBakeNormal())
                {
                    m_button.text = m_OutputTexture.texture == null ? "Bake" : "Bake  (Overwrite)";
                }
                else
                {
                    buttonEnabled = false;
                    m_button.text = $"Cannot Bake Normal From {FindInputSlot<MaterialSlot>(InputSlotId).concreteValueType.ToString().Replace("Vector", "In(") + ")"}";
                }

                if (TextureType == Enum.Type.ColorMap)
                {
                    switch (FindInputSlot<MaterialSlot>(InputSlotId).concreteValueType)
                    {
                        case ConcreteSlotValueType.Vector3:
                            m_button.text += " (RGB)";
                            break;

                        case ConcreteSlotValueType.Vector2:
                            m_button.text += " (RG)";
                            break;

                        case ConcreteSlotValueType.Vector4:
                        case ConcreteSlotValueType.Vector1:
                            m_button.text += (Alpha == Enum.Alpha.None || Format == Enum.Format.JPG) ? " (RGB)" : " (RGBA)";
                            break;

                        default:
                            break;
                    }
                }

                m_button.SetEnabled(buttonEnabled);
            }
        }
        public bool CanBakeNormal()
        {
            switch (FindInputSlot<MaterialSlot>(InputSlotId).concreteValueType)
            {
                case ConcreteSlotValueType.Vector3:
                case ConcreteSlotValueType.Vector4:                
                    return true;

                default: return false;
            }
        }
        public void BakeButtonCallback()
        {
            if (TextureType == Enum.Type.Normal && CanBakeNormal() == false)
            {
                Debug.LogError($"Cannot Bake Normal From {FindInputSlot<MaterialSlot>(0).concreteValueType.ToString().Replace("Vector", "In(") + ")"}\n");
                return;
            }

            isBaking = true;
            {
                TextureBaker.Bake(this);
            }
            isBaking = false;
        }
    }
}

using System;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using TeamCrackin.Interaction_System;

[CustomEditor(typeof(InteractionBase), true)]
public class InteractionBaseEditor : Editor
{
    private bool[] _foldoutStates;
    private List<Type> _conditionTypes;
    private List<Type> _reactionTypes;
    private Dictionary<UnityEngine.Object, bool> _componentFoldouts = new();

    private void OnEnable()
    {
        var _interaction = (InteractionBase)target;
        _foldoutStates = new bool[_interaction.conditionalReactions.Count];
        _conditionTypes = GetAllDerivedTypes<Condition>();
        _reactionTypes = GetAllDerivedTypes<Reaction>();
    }

    public override void OnInspectorGUI()
    {
        var _interaction = (InteractionBase)target;

        // Draw default inspector for base fields
        DrawDefaultInspector();
        
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Interaction Trigger", EditorStyles.boldLabel);
    
        var interactionTrigger = EditorGUILayout.ObjectField("Interaction Trigger", 
            _interaction.interactionTrigger, typeof(InteractionTrigger2D), true) as InteractionTrigger2D;
    
        if (_interaction.interactionTrigger != interactionTrigger)
        {
            _interaction.interactionTrigger = interactionTrigger;
            EditorUtility.SetDirty(_interaction);
        }

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Conditional Reactions", EditorStyles.boldLabel);

        for (var _i = 0; _i < _interaction.conditionalReactions.Count; _i++)
        {
            DrawConditionalReaction(_interaction, _i);
        }

        if (GUILayout.Button("Add Conditional Reaction"))
        {
            AddConditionalReaction(_interaction);
        }

        serializedObject.ApplyModifiedProperties();
    }

    private void DrawConditionalReaction(InteractionBase interaction, int index)
{
    var _conditionalReaction = interaction.conditionalReactions[index];
    EditorGUILayout.BeginVertical(EditorStyles.helpBox);

    // Header
    EditorGUILayout.BeginHorizontal();
    var _conditionalReactionLabel = !string.IsNullOrEmpty(_conditionalReaction.Name)
        ? _conditionalReaction.Name
        : $"Unnamed Conditional Reaction {index + 1}";
    
    _foldoutStates[index] = EditorGUILayout.Foldout(_foldoutStates[index], _conditionalReactionLabel, true);

    // Move Up, Move Down, Remove buttons
    GUI.enabled = index > 0;
    if (GUILayout.Button("▲", GUILayout.Width(25)))
    {
        MoveConditionalReaction(interaction, index, -1);
    }
    GUI.enabled = index < interaction.conditionalReactions.Count - 1;
    if (GUILayout.Button("▼", GUILayout.Width(25)))
    {
        MoveConditionalReaction(interaction, index, 1);
    }
    GUI.enabled = true;
    if (GUILayout.Button("X", GUILayout.Width(25)))
    {
        RemoveConditionalReaction(interaction, index);
        return;
    }
    EditorGUILayout.EndHorizontal();

    if (_foldoutStates[index])
    {
        EditorGUI.indentLevel++;
        _conditionalReaction.Name = EditorGUILayout.TextField("Name", _conditionalReaction.Name);
        _conditionalReaction.description = EditorGUILayout.TextField("Description", _conditionalReaction.description);

        EditorGUILayout.Space();

        // Conditions
        EditorGUILayout.LabelField("Conditions", EditorStyles.boldLabel);
        DrawConditions(_conditionalReaction);

        EditorGUILayout.Space();

        // Reactions
        EditorGUILayout.LabelField("Reactions", EditorStyles.boldLabel);
        DrawReactions(_conditionalReaction);

        EditorGUI.indentLevel--;
    }

    EditorGUILayout.EndVertical();
}

    private void DrawConditions(ConditionalReaction conditionalReaction)
    {
        for (var _i = 0; _i < conditionalReaction.conditionChecks.Count; _i++)
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            DrawComponent(conditionalReaction.conditionChecks[_i], () => RemoveCondition(conditionalReaction, _i));
            EditorGUILayout.EndVertical();
        }
        if (GUILayout.Button("Add Condition"))
        {
            ShowAddMenu(_conditionTypes, (type) => AddCondition(conditionalReaction, type));
        }
    }

    private void DrawReactions(ConditionalReaction conditionalReaction)
    {
        for (var _i = 0; _i < conditionalReaction.reactionExecutes.Count; _i++)
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
        
            var _reaction = conditionalReaction.reactionExecutes[_i];
            _reaction.reversible = EditorGUILayout.Toggle("Reversible", _reaction.reversible);
        
            DrawComponent(_reaction, () => RemoveReaction(conditionalReaction, _i));
        
            EditorGUILayout.EndVertical();
        }
    
        if (GUILayout.Button("Add Reaction"))
        {
            ShowAddMenu(_reactionTypes, (type) => AddReaction(conditionalReaction, type));
        }
    }

    private void DrawComponent(UnityEngine.Object component, Action removeAction)
    {
        if (component == null) return;

        EditorGUILayout.BeginHorizontal();

        // Foldout
        if (!_componentFoldouts.ContainsKey(component))
        {
            _componentFoldouts[component] = false;
        }
        _componentFoldouts[component] = EditorGUILayout.Foldout(_componentFoldouts[component], component.GetType().Name, true);

        GUILayout.FlexibleSpace();

        // Add checkbox for inverting condition if the component is a Condition
        if (component is Condition)
        {
            var _serializedComponent = new SerializedObject(component);
            var _invertResultProperty = _serializedComponent.FindProperty("invertResult");
            
            EditorGUI.BeginChangeCheck();

            // Store the original label width
            var _originalLabelWidth = EditorGUIUtility.labelWidth;
            
            // Set a custom label width for our "Invert" label
            EditorGUIUtility.labelWidth = 80f;

            // Use a single PropertyField for both label and checkbox
            var _newInvertValue = EditorGUILayout.Toggle("Invert", _invertResultProperty.boolValue);

            // Restore the original label width
            EditorGUIUtility.labelWidth = _originalLabelWidth;
            
            if (EditorGUI.EndChangeCheck())
            {
                _invertResultProperty.boolValue = _newInvertValue;
                _serializedComponent.ApplyModifiedProperties();
            }
        }

        GUILayout.Space(10);

        if (GUILayout.Button("X", GUILayout.Width(25)))
        {
            removeAction.Invoke();
            return;
        }
        EditorGUILayout.EndHorizontal();

        if (_componentFoldouts[component])
        {
            EditorGUI.indentLevel++;
            DrawComponentFields(component);
            EditorGUI.indentLevel--;
        }
    }

    private void DrawComponentFields(UnityEngine.Object component)
    {
        var _serializedComponent = new SerializedObject(component);
        var _property = _serializedComponent.GetIterator();
        var _enterChildren = true;
        while (_property.NextVisible(_enterChildren))
        {
            if (_property.name == "m_Script" || _property.name == "invertResult") continue;
            EditorGUILayout.PropertyField(_property, true);
            _enterChildren = false;
        }
        _serializedComponent.ApplyModifiedProperties();
    }

    private void AddConditionalReaction(InteractionBase interaction)
    {
        var _reactionObject = new GameObject("New Conditional Reaction");
        _reactionObject.transform.SetParent(interaction.transform);
        var _newConditionalReaction = _reactionObject.AddComponent<ConditionalReaction>();
        interaction.conditionalReactions.Add(_newConditionalReaction);
        Array.Resize(ref _foldoutStates, interaction.conditionalReactions.Count);
        _foldoutStates[_foldoutStates.Length - 1] = true; // Expand the new reaction
    }

    private void RemoveConditionalReaction(InteractionBase interaction, int index)
    {
        var _reaction = interaction.conditionalReactions[index];
        if (_reaction != null)
        {
            DestroyImmediate(_reaction.gameObject);
            interaction.conditionalReactions.RemoveAt(index);
            Array.Resize(ref _foldoutStates, interaction.conditionalReactions.Count);
        }
    }

    private void MoveConditionalReaction(InteractionBase interaction, int index, int direction)
    {
        var _item = interaction.conditionalReactions[index];
        interaction.conditionalReactions.RemoveAt(index);
        interaction.conditionalReactions.Insert(index + direction, _item);
        
        // Move the foldout state as well
        var _foldoutState = _foldoutStates[index];
        _foldoutStates[index] = _foldoutStates[index + direction];
        _foldoutStates[index + direction] = _foldoutState;
    }

    private void RemoveCondition(ConditionalReaction conditionalReaction, int index)
    {
        var _condition = conditionalReaction.conditionChecks[index];
        if (_condition != null)
        {
            DestroyImmediate(_condition.gameObject);
            conditionalReaction.conditionChecks.RemoveAt(index);
        }
    }

    private void RemoveReaction(ConditionalReaction conditionalReaction, int index)
    {
        var _reaction = conditionalReaction.reactionExecutes[index];
        if (_reaction != null)
        {
            DestroyImmediate(_reaction.gameObject);
            conditionalReaction.reactionExecutes.RemoveAt(index);
        }
    }

    private void ShowAddMenu(List<Type> types, Action<Type> addAction)
    {
        var _menu = new GenericMenu();
        foreach (var _type in types)
        {
            _menu.AddItem(new GUIContent(_type.Name), false, () => addAction(_type));
        }
        _menu.ShowAsContext();
    }

    private void AddCondition(ConditionalReaction conditionalReaction, Type type)
    {
        var _conditionObject = new GameObject(type.Name);
        _conditionObject.transform.SetParent(conditionalReaction.transform);
        var _newCondition = (Condition)_conditionObject.AddComponent(type);
        conditionalReaction.conditionChecks.Add(_newCondition);
    }

    private void AddReaction(ConditionalReaction conditionalReaction, Type type)
    {
        var _reactionObject = new GameObject(type.Name);
        _reactionObject.transform.SetParent(conditionalReaction.transform);
        var _newReaction = (Reaction)_reactionObject.AddComponent(type);
        conditionalReaction.reactionExecutes.Add(_newReaction);
    }

    private List<Type> GetAllDerivedTypes<T>() where T : class
    {
        return AppDomain.CurrentDomain.GetAssemblies()
            .SelectMany(assembly => assembly.GetTypes())
            .Where(type => type.IsClass && !type.IsAbstract && type.IsSubclassOf(typeof(T)))
            .ToList();
    }
}